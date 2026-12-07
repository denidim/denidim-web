namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Common;

    using Xunit;

    // The page of an example site through the whole stack. Looked at closely on the garage, the
    // example it was drawn on, and on the site in daily use, which has fewer blocks.
    public class ExamplePageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/work/three-ramps-garage";

        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the page alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly SqliteWebApplicationFactory server;

        public ExamplePageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task ThePageOpensWithItsHeadingItsTitleAndItsOneAddress()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync(Address + "?utm_source=somewhere");
            var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Single(Regex.Matches(html, "<h1[ >]"));
            Assert.Contains("<h1>Three Ramps Garage: a fixed price and a booking for every job.</h1>", html);

            // The business's name follows the title. The mark in front is this host's.
            Assert.Contains("<title>[DEVELOPMENT] Three Ramps Garage, an Example Garage Website with Booking - " + GlobalConstants.SystemName + "</title>", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost" + Address + "\" />", html);
        }

        // On a phone the head is the whole first screen. It says what the site is, what a site
        // like it costs and carries the button that opens it.
        [Fact]
        public async Task TheHeadSaysWhatItIsWhatASiteLikeItCostsAndOpensIt()
        {
            var head = PageParts.Of(await this.MainAsync(Address), "header");

            Assert.Contains("<li><a href=\"/work\">Example sites</a></li>", head);
            Assert.Contains("<li aria-current=\"page\">Three Ramps Garage</li>", head);
            Assert.Contains("<p class=\"tag mono\">Example · Website with booking and quotes</p>", head);
            Assert.Contains("<p class=\"page-price\">A site like this one starts from " + Pound + "2,500.</p>", head);
            Assert.Contains("<a class=\"btn\" href=\"https://three-ramps.denidimweb.co.uk\">Open the site", head);
        }

        // The two pictures stand straight under the head: they load at once, and each says its
        // size, so the page does not jump when they arrive.
        [Fact]
        public async Task TheTwoPicturesLoadAtOnceWithTheirSizes()
        {
            var pair = PageParts.Of(await this.MainAsync(Address), "figure");

            Assert.Contains("src=\"/img/work/three-ramps-garage-desktop.webp\"", pair);
            Assert.Contains("/img/work/three-ramps-garage-desktop-small.webp 720w", pair);
            Assert.Contains("width=\"1440\"", pair);
            Assert.Contains("height=\"1688\"", pair);
            Assert.DoesNotContain("loading=\"lazy\"", pair);
        }

        [Fact]
        public async Task ThePageShowsTheBlocksOfTheExample()
        {
            var main = await this.MainAsync(Address);

            Assert.Contains("<span class=\"mono\">Try this first</span>", main);
            Assert.Contains("<h2>What it does.</h2>", main);
            Assert.Equal(6, Regex.Matches(Regex.Match(main, "<ol class=\"does\">.*?</ol>", RegexOptions.Singleline).Value, "<li>").Count);
            Assert.Contains("<h2>When it is yours.</h2>", main);
            Assert.Contains("<h2>What it would cost.</h2>", main);
            Assert.Contains("<p class=\"example-note\">Three Ramps Garage is an example.", main);
            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
        }

        // An example leads to its kinds and to its service, as the search plan asks: every link
        // between them runs both ways.
        [Fact]
        public async Task ThePageLeadsToItsKindsAndItsService()
        {
            var main = await this.MainAsync(Address);

            var made = Regex.Match(main, "<div class=\"made\">.*?</div>\\s*</div>", RegexOptions.Singleline).Value;
            Assert.Contains("<a href=\"/websites-for/garages\">Garages</a>", made);
            Assert.Contains("<a href=\"/services/website-with-booking-and-quotes\">Website with booking and quotes</a>", made);
        }

        // The site in daily use is no example: nothing to try first, no "when it is yours", no
        // note that it is invented, and its button says it is live.
        [Fact]
        public async Task TheSiteInDailyUseHasNoTryThisAndNoNoteOfAnExample()
        {
            var main = await this.MainAsync("/work/plumbing-handyman-surrey");

            Assert.Contains("<p class=\"tag mono\">Live · in daily use · Custom system</p>", main);
            Assert.Contains("href=\"https://plumbing-handyman-surrey.co.uk\">See it live", main);
            Assert.DoesNotContain("Try this first", main);
            Assert.DoesNotContain("When it is yours.", main);
            Assert.DoesNotContain("class=\"example-note\"", main);
        }

        [Theory]
        [InlineData("/work/no-such-site")]
        [InlineData("/work/Three-Ramps-Garage")]
        public async Task AnAddressNoShownExampleHasIsNotFound(string address)
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync(address);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private async Task<string> MainAsync(string address)
        {
            HttpClient client = this.server.CreateClient();

            return PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync(address)), "main");
        }
    }
}
