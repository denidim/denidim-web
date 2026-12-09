namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Common;

    using Xunit;

    // The frame every page wears: the bar at the top and the foot at the bottom.
    public class FrameWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public FrameWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task EveryPageCarriesTheMenuAndTheContactDetails()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync("/");
            var bar = PageParts.Of(html, "header");
            var foot = PageParts.Of(html, "footer");

            foreach (var page in new[] { "/work", "/services", "/pricing", "/about" })
            {
                Assert.Contains("href=\"" + page + "\"", bar);
            }

            // The phone and the address are written once, in the code, and shown from there.
            Assert.Contains("href=\"tel:" + GlobalConstants.ContactPhoneNumber + "\"", bar);
            Assert.Contains(GlobalConstants.ContactPhoneText, bar);
            Assert.Contains("href=\"mailto:" + GlobalConstants.ContactEmail + "\"", foot);
            Assert.Contains("href=\"tel:" + GlobalConstants.ContactPhoneNumber + "\"", foot);
        }

        // The button that opens the menu on a phone is told which list it opens, and starts by
        // saying the list is shut. A screen reader reads both.
        [Fact]
        public async Task TheMenuButtonNamesTheMenuItOpens()
        {
            HttpClient client = this.server.CreateClient();

            var bar = PageParts.Of(await client.GetStringAsync("/"), "header");

            Assert.Contains("id=\"site-menu\"", bar);
            Assert.Contains("aria-controls=\"site-menu\"", bar);
            Assert.Contains("aria-expanded=\"false\"", bar);
        }

        // No link in the menu or the footer leads a visitor to "not found", or to any other
        // error.
        [Fact]
        public async Task EveryLinkInTheFrameLeadsToAPage()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync("/");
            List<string> linked = Regex
                .Matches(PageParts.Of(html, "header") + PageParts.Of(html, "footer"), "href=\"(/[^\"]*)\"")
                .Select(match => match.Groups[1].Value)
                .Distinct()
                .ToList();

            Assert.NotEmpty(linked);
            foreach (var address in linked)
            {
                HttpResponseMessage response = await client.GetAsync(address);
                Assert.True(response.IsSuccessStatusCode, address + " answers " + (int)response.StatusCode + ".");
            }
        }

        // Every icon the head names is there. A browser also asks for /favicon.ico on its own,
        // without reading the head, so that address answers too.
        [Fact]
        public async Task EveryIconTheHeadNamesIsThere()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync("/");
            List<string> icons = Regex
                .Matches(PageParts.Of(html, "head"), "<link rel=\"(?:icon|apple-touch-icon)\" href=\"([^\"]+)\"")
                .Select(match => match.Groups[1].Value)
                .Append("/favicon.ico")
                .ToList();

            Assert.Equal(4, icons.Count);
            foreach (var address in icons)
            {
                HttpResponseMessage response = await client.GetAsync(address);
                Assert.True(response.IsSuccessStatusCode, address + " answers " + (int)response.StatusCode + ".");
            }
        }
    }
}
