namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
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

    // The stylesheets are combined into two files from two lists: the public pages'
    // (SiteStylesheets) and the admin panel's (AdminStylesheets). A file that is on disk and in
    // neither list is never loaded, and nothing says so: the page just looks wrong.
    public class StylesheetsTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string PanelFolder = "/css/admin/";

        private readonly SqliteWebApplicationFactory server;

        public StylesheetsTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public void EveryStylesheetOnDiskIsInAListAndEveryOneListedIsOnDisk()
        {
            var listed = SiteStylesheets.SourceFiles
                .Union(AdminStylesheets.SourceFiles)
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();

            Assert.Equal(this.OnDisk(), listed);
        }

        // Every visitor downloads the public bundle. The panel's styles in it would be weight
        // for every page and of use to nobody but the business.
        [Fact]
        public void ThePanelsStylesheetsAreInThePanelsListAndNotInThePublicOne()
        {
            Assert.DoesNotContain(SiteStylesheets.SourceFiles, path => path.StartsWith(PanelFolder, StringComparison.Ordinal));

            var panelsOwn = this.OnDisk().Where(path => path.StartsWith(PanelFolder, StringComparison.Ordinal)).ToList();
            Assert.NotEmpty(panelsOwn);
            Assert.All(panelsOwn, path => Assert.Contains(path, AdminStylesheets.SourceFiles));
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

        // The panel's combined file, outside a developer's machine: there, and with the panel's
        // styles and the site's forms in it.
        [Fact]
        public async Task ACopyThatIsNotADevelopersMachineServesThePanelsCombinedStylesheet()
        {
            using WebApplicationFactory<Program> staging = this.server.WithWebHostBuilder(
                builder => builder.UseEnvironment(Environments.Staging));
            HttpClient client = staging.CreateClient();

            HttpResponseMessage combined = await client.GetAsync(AdminStylesheets.BundleRoute);
            var css = await combined.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, combined.StatusCode);
            Assert.Contains(".admin-frame", css);
            Assert.Contains(".admin-card", css);
            Assert.Contains(".field", css);
            Assert.DoesNotContain("#cookieConsent", css);
        }

        private List<string> OnDisk()
        {
            var webRoot = this.server.Services.GetRequiredService<IWebHostEnvironment>().WebRootPath;

            return Directory
                .GetFiles(Path.Combine(webRoot, "css"), "*.css", SearchOption.AllDirectories)
                .Select(path => "/" + Path.GetRelativePath(webRoot, path).Replace('\\', '/'))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();
        }
    }
}
