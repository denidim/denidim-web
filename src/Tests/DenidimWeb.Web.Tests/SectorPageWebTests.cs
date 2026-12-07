namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Xunit;

    // The pages of the kinds of business through the whole stack, over the data the site starts
    // with: eight kinds, each with its examples and the services that suit it. Looked at closely
    // on the garages, the page that was drawn.
    public class SectorPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the page alike, and the two would still match. In the table of the
        // eight pages below it is written as "#".
        private const char Pound = (char)163;

        private static readonly string[] Kinds =
        {
            "tradesmen", "plumbers", "garages", "carpet-cleaners", "salons", "shops", "artists", "consultancies",
        };

        private readonly SqliteWebApplicationFactory server;

        public SectorPageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // Each page is written for its own search: its title is that search with the price of
        // the service the kind starts with, and nothing follows it.
        [Theory]
        [InlineData("tradesmen", "Website Design for Tradesmen from #750, Pay Once and Own It", "Website design for tradesmen.")]
        [InlineData("plumbers", "Web Design for Plumbers and Heating Engineers from #750", "Web design for plumbers and heating engineers.")]
        [InlineData("garages", "Garage Website Design with MOT and Service Booking from #2,500", "Garage website design, with MOT and service booking.")]
        [InlineData("carpet-cleaners", "Carpet Cleaning Website Design from #750, Pay Once and Own It", "Website design for carpet cleaners.")]
        [InlineData("salons", "Salon Website Design for Nail and Beauty Salons from #750", "Website design for nail and beauty salons.")]
        [InlineData("shops", "Websites for Independent Shops: Sell Online from #3,000", "Websites for independent shops.")]
        [InlineData("artists", "Website Design for Artists and Makers from #750", "Website design for artists and makers.")]
        [InlineData("consultancies", "Website Design for Consultancies and Professional Firms from #750", "Website design for consultancies.")]
        public async Task EachPageOpensWithItsOwnTitleAndHeading(string slug, string title, string heading)
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/websites-for/" + slug + "?utm_source=somewhere");
            var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Single(Regex.Matches(html, "<h1[ >]"));
            Assert.Contains("<h1>" + heading + "</h1>", html);

            // The mark in front is this host's.
            Assert.Contains("<title>[DEVELOPMENT] " + title.Replace('#', Pound) + "</title>", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/websites-for/" + slug + "\" />", html);
        }

        // The examples are the cards of the kind's own, the live site first. The services are
        // the rows of the list of services, in their own order, each leading to its page.
        [Theory]
        [InlineData("tradesmen", "plumbing-handyman-surrey brightpile-carpet-cleaning", "small-business-website website-with-booking-and-quotes bespoke-booking-system google-business-profile-setup local-seo")]
        [InlineData("plumbers", "plumbing-handyman-surrey", "small-business-website website-with-booking-and-quotes bespoke-booking-system google-business-profile-setup local-seo")]
        [InlineData("garages", "three-ramps-garage", "small-business-website website-with-booking-and-quotes google-business-profile-setup local-seo")]
        [InlineData("carpet-cleaners", "brightpile-carpet-cleaning", "small-business-website website-with-booking-and-quotes google-business-profile-setup local-seo")]
        [InlineData("salons", "topcoat-and-tea", "small-business-website website-with-booking-and-quotes google-business-profile-setup social-media-management")]
        [InlineData("shops", "pitch-circle-wheels deyana-art", "online-shop website-support social-media-management")]
        [InlineData("artists", "deyana-art", "small-business-website online-shop social-media-management")]
        [InlineData("consultancies", "zorie-immersive-studio", "small-business-website website-support")]
        public async Task EachPageListsItsExamplesAndItsServices(string slug, string examples, string services)
        {
            var main = await this.MainAsync("/websites-for/" + slug);

            var cards = Regex.Match(main, "<div class=\"works\">.*?</section>", RegexOptions.Singleline).Value;
            Assert.Equal(
                examples.Split(' '),
                Regex.Matches(cards, "<a href=\"/work/([a-z-]+)\">About this site</a>").Select(x => x.Groups[1].Value));

            var rows = Regex.Match(main, "<ol class=\"rows\">.*?</ol>", RegexOptions.Singleline).Value;
            Assert.Equal(
                services.Split(' '),
                Regex.Matches(rows, "<a href=\"/services/([a-z-]+)\">").Select(x => x.Groups[1].Value));

            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
        }

        // Eight pages that opened with the same lines would be one page eight times over, the
        // kind a search engine reads as written only to be found.
        [Fact]
        public async Task NoTwoPagesShareALede()
        {
            var ledes = new List<string>();
            foreach (string slug in Kinds)
            {
                var head = PageParts.Of(await this.MainAsync("/websites-for/" + slug), "header");
                ledes.Add(Regex.Match(head, "<p class=\"lede\">(.*?)</p>", RegexOptions.Singleline).Groups[1].Value);
            }

            Assert.All(ledes, x => Assert.NotEmpty(x));
            Assert.Equal(Kinds.Length, ledes.Distinct().Count());
        }

        // On a phone the head is the whole first screen. It says whom the sites are for, what
        // the service the kind starts with costs, and carries the two buttons.
        [Fact]
        public async Task TheHeadSaysWhatTheFirstSiteCostsAndLeadsToTheExamples()
        {
            var main = await this.MainAsync("/websites-for/garages");
            var head = PageParts.Of(main, "header");

            Assert.Contains("<li><a href=\"/\">Home</a></li>", head);
            Assert.Contains("<li aria-current=\"page\">Websites for garages</li>", head);
            Assert.Matches("<p class=\"page-price\"><span class=\"mono\">Website with booking and quotes</span>\\s*<span class=\"price\">from " + Pound + "2,500</span>\\s*</p>", head);
            Assert.Contains("<a class=\"btn ghost\" href=\"#examples\">See the example</a>", head);
            Assert.Contains("<section class=\"part\" id=\"examples\">", main);
        }

        [Fact]
        public async Task ThePageShowsWhatASiteForTheKindHasToDoAndWhatItCosts()
        {
            var main = await this.MainAsync("/websites-for/garages");

            Assert.Contains("<h2>What a garage's website has to do.</h2>", main);
            Assert.Equal(5, Regex.Matches(Regex.Match(main, "<ol class=\"needs\">.*?</ol>", RegexOptions.Singleline).Value, "<li>").Count);
            Assert.Contains("<h2>Open one and try it.</h2>", main);
            Assert.Contains("<h2>What it costs.</h2>", main);
            Assert.Contains("<p class=\"mono\">Pay once and own it</p>", main);
        }

        [Theory]
        [InlineData("/websites-for/no-such-kind")]
        [InlineData("/websites-for/Garages")]
        [InlineData("/websites-for")]
        public async Task AnAddressNoKindWithAPageHasIsNotFound(string address)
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
