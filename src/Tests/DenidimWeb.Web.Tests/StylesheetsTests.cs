namespace DenidimWeb.Web.Tests
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;

    using Xunit;

    // The stylesheets are combined into one file from a list (SiteStylesheets). A file that is
    // on disk and not in the list is never loaded, and nothing says so: the page just looks wrong.
    public class StylesheetsTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public StylesheetsTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public void EveryStylesheetOnDiskIsInTheListAndEveryOneListedIsOnDisk()
        {
            var webRoot = this.server.Services.GetRequiredService<IWebHostEnvironment>().WebRootPath;

            var onDisk = Directory
                .GetFiles(Path.Combine(webRoot, "css"), "*.css", SearchOption.AllDirectories)
                .Select(path => "/" + Path.GetRelativePath(webRoot, path).Replace('\\', '/'))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();

            var listed = SiteStylesheets.SourceFiles
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();

            Assert.Equal(onDisk, listed);
        }

        // On a developer's machine a page links each source file by itself, which is easier to
        // debug.
        [Fact]
        public async Task OnADevelopersMachineThePageLinksEachStylesheetByItself()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync("/");

            foreach (var stylesheet in SiteStylesheets.SourceFiles)
            {
                Assert.Contains("href=\"" + stylesheet + "?v=", html);
            }
        }

        // Anywhere else, the live site included, a page links the one combined file, and that
        // file is really there with the styles in it. The test host is a developer's machine, so
        // nothing else would notice the combined file missing before a deploy did.
        [Fact]
        public async Task ACopyThatIsNotADevelopersMachineLinksTheOneCombinedStylesheet()
        {
            using WebApplicationFactory<Program> staging = this.server.WithWebHostBuilder(
                builder => builder.UseEnvironment(Environments.Staging));
            HttpClient client = staging.CreateClient();

            var html = await client.GetStringAsync("/");

            Match link = Regex.Match(html, "href=\"(/css/site\\.min\\.css[^\"]*)\"");
            Assert.True(link.Success, "The page does not link the combined stylesheet.");
            Assert.DoesNotContain("/css/base/base.css", html);

            HttpResponseMessage combined = await client.GetAsync(WebUtility.HtmlDecode(link.Groups[1].Value));
            var css = await combined.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, combined.StatusCode);
            Assert.Contains(".environment-strip", css);
            Assert.Contains("#cookieConsent", css);
        }
    }
}
