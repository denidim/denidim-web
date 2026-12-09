namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Xunit;

    // Place pages through the whole stack.
    public class PlacePageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string SurreyAddress = "/web-design/surrey";

        private const char Pound = (char)163;

        private readonly SqliteWebApplicationFactory server;

        public PlacePageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task SurreyPageOpensWithStandaloneTitleResolvedPriceAndLocalProject()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync(SurreyAddress);
            var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Single(Regex.Matches(html, "<h1[ >]"));
            Assert.Contains("Web design in Surrey.", PageParts.Of(html, "h1"));
            Assert.Contains("<title>[DEVELOPMENT] Web Design in Surrey from " + Pound + "750, Pay Once and Own It</title>", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/web-design/surrey\" />", html);

            var main = PageParts.Of(html, "main");
            Assert.Contains("Built for Surrey businesses, proven here.", main);
            Assert.Contains("href=\"/work/plumbing-handyman-surrey\"", main);
            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
        }

        [Fact]
        public async Task AnUnknownPlaceAnswersNotFound()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/web-design/no-such-town");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
