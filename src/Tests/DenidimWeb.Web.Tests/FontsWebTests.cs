namespace DenidimWeb.Web.Tests
{
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.Extensions.Hosting;

    using Xunit;

    // The fonts are the site's own files (wwwroot/fonts, named in fonts.css). A wrong file name
    // there raises no error anywhere: the page simply comes out in another font.
    public class FontsWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public FontsWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // Read from the combined stylesheet of a copy that is not a developer's machine, because
        // that is the file a visitor gets.
        [Fact]
        public async Task EveryFontTheStylesheetNamesIsServedAndMayBeKeptForAYear()
        {
            using WebApplicationFactory<Program> staging = this.server.WithWebHostBuilder(
                builder => builder.UseEnvironment(Environments.Staging));
            HttpClient client = staging.CreateClient();

            var fonts = await FontsNamedByTheStylesheet(client);

            Assert.NotEmpty(fonts);
            foreach (var font in fonts)
            {
                HttpResponseMessage response = await client.GetAsync(font);

                Assert.True(response.StatusCode == HttpStatusCode.OK, font + " is not served.");
                Assert.Equal("font/woff2", response.Content.Headers.ContentType?.MediaType);
                Assert.Equal(
                    "public, max-age=31536000, immutable",
                    Assert.Single(response.Headers.GetValues("Cache-Control")));
            }
        }

        // The page asks for the headline font before the stylesheet has been read. If the two
        // name it differently, by so much as a query string, the browser fetches it twice.
        [Fact]
        public async Task TheFontThePageAsksForEarlyIsOneTheStylesheetNames()
        {
            using WebApplicationFactory<Program> staging = this.server.WithWebHostBuilder(
                builder => builder.UseEnvironment(Environments.Staging));
            HttpClient client = staging.CreateClient();

            var html = await client.GetStringAsync("/");
            var askedForEarly = Regex
                .Matches(html, "<link rel=\"preload\" href=\"([^\"]+)\" as=\"font\"")
                .Select(match => WebUtility.HtmlDecode(match.Groups[1].Value))
                .ToList();
            var fonts = await FontsNamedByTheStylesheet(client);

            Assert.NotEmpty(askedForEarly);
            Assert.All(askedForEarly, font => Assert.Contains(font, fonts));
        }

        private static async Task<string[]> FontsNamedByTheStylesheet(HttpClient client)
        {
            var html = await client.GetStringAsync("/");
            Match link = Regex.Match(html, "href=\"(/css/site\\.min\\.css[^\"]*)\"");
            Assert.True(link.Success, "The page does not link the combined stylesheet.");

            var css = await client.GetStringAsync(WebUtility.HtmlDecode(link.Groups[1].Value));

            return Regex
                .Matches(css, "url\\([\"']?(/fonts/[^\"')]+)[\"']?\\)")
                .Select(match => match.Groups[1].Value)
                .Distinct()
                .ToArray();
        }
    }
}
