namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Xunit;

    // The Terms page through the whole stack.
    public class TermsPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/terms";

        private const char Pound = (char)163;

        private readonly SqliteWebApplicationFactory server;

        public TermsPageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task ThePageOpensWithAllNineClausesAndPricesFromTheDatabase()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync(Address);
            var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Single(Regex.Matches(html, "<h1[ >]"));
            Assert.Contains("Plain terms, agreed in writing.", PageParts.Of(html, "h1"));
            Assert.Contains("<title>[DEVELOPMENT] Terms - Denidim Web Services</title>", html);
            Assert.Contains("<meta name=\"description\" content=\"Plain-English terms for websites,", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/terms\" />", html);

            var main = PageParts.Of(html, "main");
            Assert.Equal(9, Regex.Matches(main, "<h2>[^<]+</h2>\\s*<div class=\"clause-body\">").Count);

            foreach (string price in new[] { "750", "250", "2,500", "3,000", "5,000", "500", "350", "1,750", "60", "35", "240", "180" })
            {
                Assert.Contains(Pound + price, main);
            }

            Assert.Contains("href=\"mailto:work@denidimweb.co.uk\"", main);
            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
        }
    }
}
