namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Xunit;

    // The FAQ page and service-page questions through the whole stack.
    public class FaqPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/faq";

        private const char Pound = (char)163;

        private readonly SqliteWebApplicationFactory server;

        public FaqPageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task ThePageOpensWithAllNineteenQuestionsResolvedPricesAndNoFaqJsonLd()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync(Address);
            var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Single(Regex.Matches(html, "<h1[ >]"));
            Assert.Contains("Questions people ask before they start.", PageParts.Of(html, "h1"));
            Assert.Contains("<title>[DEVELOPMENT] Questions - Denidim Web Services</title>", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/faq\" />", html);

            var main = PageParts.Of(html, "main");
            Assert.Equal(19, Regex.Matches(main, "class=\"faq-item\"").Count);

            foreach (string price in new[] { "750", "250", "2,500", "3,000", "5,000", "1,750", "35", "500", "350", "60" })
            {
                Assert.Contains(Pound + price, main);
            }

            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
            Assert.DoesNotContain("FAQPage", html);
        }

        [Fact]
        public async Task AServicePageShowsItsOwnQuestionsAndLinksToTheFaqPage()
        {
            HttpClient client = this.server.CreateClient();

            var html = WebUtility.HtmlDecode(await client.GetStringAsync("/services/bespoke-booking-system"));
            var main = PageParts.Of(html, "main");

            Assert.Contains("Common questions.", main);
            Assert.Contains("Why does a custom system start with a paid written description?", main);
            Assert.Contains("For " + Pound + "500 we map out every screen", main);
            Assert.Contains("href=\"/faq\"", main);
        }
    }
}
