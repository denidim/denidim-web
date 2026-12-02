namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Common;

    using Xunit;

    // The frame every page wears: the bar at the top and the foot at the bottom.
    public class FrameWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        // Pages the frame links to that are not built yet. The site is being built page by page,
        // and its menu and footer already name them all.
        //
        // A page comes off this list in the commit that builds it: the test below fails while a
        // built page is still listed. The list has to be empty before the site goes live, and
        // then no link in the frame can lead a visitor to "not found".
        private static readonly string[] NotBuiltYet =
        {
            "/about",
            "/contact",
            "/cookies",
            "/faq",
            "/free-homepage-design",
            "/how-it-works",
            "/pricing",
            "/privacy",
            "/reviews",
            "/services",
            "/services/bespoke-booking-system",
            "/services/google-business-profile-setup",
            "/services/local-seo",
            "/services/online-shop",
            "/services/small-business-website",
            "/services/social-media-management",
            "/services/website-support",
            "/services/website-with-booking-and-quotes",
            "/terms",
            "/web-design/surrey",
            "/websites-for/artists",
            "/websites-for/carpet-cleaners",
            "/websites-for/consultancies",
            "/websites-for/plumbers",
            "/websites-for/salons",
            "/websites-for/shops",
            "/websites-for/tradesmen",
            "/work",
        };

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
            var bar = Part(html, "header");
            var foot = Part(html, "footer");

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

            var bar = Part(await client.GetStringAsync("/"), "header");

            Assert.Contains("id=\"site-menu\"", bar);
            Assert.Contains("aria-controls=\"site-menu\"", bar);
            Assert.Contains("aria-expanded=\"false\"", bar);
        }

        [Fact]
        public async Task ALinkInTheFrameLeadsToAPageOrToOneKnownAsNotBuiltYet()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync("/");
            List<string> linked = Regex
                .Matches(Part(html, "header") + Part(html, "footer"), "href=\"(/[^\"]*)\"")
                .Select(match => match.Groups[1].Value)
                .Distinct()
                .OrderBy(address => address, System.StringComparer.Ordinal)
                .ToList();

            var missing = new List<string>();
            foreach (var address in linked)
            {
                HttpResponseMessage response = await client.GetAsync(address);
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    missing.Add(address);
                }
                else
                {
                    Assert.True(response.IsSuccessStatusCode, address + " answers " + (int)response.StatusCode + ".");
                }
            }

            Assert.Equal(NotBuiltYet, missing);
        }

        // The piece of a page between the opening and the closing tag of the first such element,
        // read as a browser reads it: the page writes the "+" of a phone number as a code.
        private static string Part(string html, string element)
        {
            Match part = Regex.Match(html, "<" + element + "[ >].*?</" + element + ">", RegexOptions.Singleline);
            Assert.True(part.Success, "The page has no <" + element + ">.");

            return WebUtility.HtmlDecode(part.Value);
        }
    }
}
