namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Xunit;

    // The About page through the whole stack.
    public class AboutPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/about";

        private const char Pound = (char)163;

        private readonly SqliteWebApplicationFactory server;

        public AboutPageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task ThePageOpensWithItsHeadingTitleDescriptionAndBreadcrumbs()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync(Address);
            var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Single(Regex.Matches(html, "<h1[ >]"));
            Assert.Contains("Built by one developer, from the ground up.", PageParts.Of(html, "h1"));
            Assert.Contains("<title>[DEVELOPMENT] About - Denidim Web Services</title>", html);
            Assert.Contains("<meta name=\"description\" content=\"Denidim Web Services builds fast, custom websites,", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/about\" />", html);

            var main = PageParts.Of(html, "main");
            Assert.Contains("Home", main);
            Assert.Contains("I'm Denis, the developer behind Denidim Web Services.", main);
            Assert.Contains("href=\"/work/plumbing-handyman-surrey\"", main);
            Assert.Contains("href=\"/web-design/surrey\"", main);
            Assert.Contains("from " + Pound + "750", main);
            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
            Assert.DoesNotMatch("\\bAI\\b", main);
        }
    }
}
