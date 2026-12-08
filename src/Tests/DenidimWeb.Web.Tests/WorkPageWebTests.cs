namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Common;

    using Xunit;

    // The list of the example sites through the whole stack, over the data the site starts
    // with: seven examples under eight kinds of business.
    public class WorkPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/work";

        private readonly SqliteWebApplicationFactory server;

        public WorkPageWebTests(SqliteWebApplicationFactory server)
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
            Assert.Contains("<h1>Websites you can open and try.</h1>", html);

            // The business's name follows the title. The mark in front is this host's.
            Assert.Contains("<title>[DEVELOPMENT] Example Websites You Can Open and Try - " + GlobalConstants.SystemName + "</title>", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/work\" />", html);
        }

        [Fact]
        public async Task ThePageCarriesItsBreadcrumbs()
        {
            var main = await this.MainAsync();

            var trail = PageParts.Of(main, "nav");
            Assert.Contains("<li><a href=\"/\">Home</a></li>", trail);
            Assert.Contains("<li aria-current=\"page\">Example sites</li>", trail);
        }

        // Every example that is shown has a card, the live site first and across the whole
        // row. Each card leads both to the site and to its own page here.
        [Fact]
        public async Task ThePageShowsACardForEachOfTheSevenExamples()
        {
            var main = await this.MainAsync();

            Assert.Equal(7, Regex.Matches(main, "<article class=\"ex[ \"]").Count);
            Assert.Matches("<div class=\"works\">\\s*<article class=\"ex live\">", main);
            Assert.Contains("href=\"https://plumbing-handyman-surrey.co.uk\">See it live", main);
            Assert.Contains("href=\"https://three-ramps.denidimweb.co.uk\">Open the site", main);
            Assert.Contains("<a href=\"/work/three-ramps-garage\">About this site</a>", main);
            Assert.Contains("src=\"/img/work/three-ramps-garage-desktop-small.webp\"", main);
        }

        // The first card is on the first screen: its two pictures load at once, the computer's
        // first. The twelve of the other six cards load when they are reached.
        [Fact]
        public async Task OnlyTheFirstCardLoadsItsPicturesAtOnce()
        {
            var main = await this.MainAsync();

            Assert.Single(Regex.Matches(main, "fetchpriority=\"high\""));
            Assert.Equal(12, Regex.Matches(main, "loading=\"lazy\"").Count);
        }

        // What a site like each one costs, from the prices of the services. The live site has
        // no price line on its card: what it cost is a sentence of its own page.
        [Fact]
        public async Task EveryExampleButTheLiveSiteSaysWhatASiteLikeItCosts()
        {
            var main = await this.MainAsync();

            Assert.Equal(6, Regex.Matches(main, "<p class=\"cost\">").Count);
            Assert.Contains("<p class=\"cost\">A site like this: from " + (char)163 + "1,290</p>", main);
            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
        }

        // Each kind of business that has an example leads to its own page.
        [Fact]
        public async Task TheLineOfKindsLeadsToEachOfTheEightKinds()
        {
            var main = await this.MainAsync();

            var kinds = Regex.Match(main, "<nav class=\"kinds mono\".*?</nav>", RegexOptions.Singleline).Value;
            Assert.Equal(8, Regex.Matches(kinds, "href=\"/websites-for/[a-z-]+\"").Count);
            Assert.Contains("<a href=\"/websites-for/garages\">Garages</a>", kinds);
        }

        private async Task<string> MainAsync()
        {
            HttpClient client = this.server.CreateClient();

            return PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync(Address)), "main");
        }
    }
}
