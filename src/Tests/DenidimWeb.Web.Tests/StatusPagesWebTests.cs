namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using Xunit;

    // The site's own pages for a request that ends in an error status, through the whole stack.
    public class StatusPagesWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public StatusPagesWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // The visitor reads the site's own words in the site's own frame, and a search engine
        // still reads "not found": a "not found" page that answers 200 is listed as a real page.
        [Theory]
        [InlineData("/no-such-page")]
        [InlineData("/Home/NoSuchAction")]
        public async Task AnAddressThatIsNotThereGetsTheSitesOwnPageAndStillSaysNotFound(string address)
        {
            HttpClient client = this.server.CreateClient();
            using var request = new HttpRequestMessage(HttpMethod.Get, address);
            request.Headers.Add("Accept", "text/html");

            HttpResponseMessage response = await client.SendAsync(request);
            var html = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Contains("find that page.", html);
            Assert.Contains("<title>[DEVELOPMENT] Page Not Found - Denidim Web Services</title>", html);
        }

        // A script fetching data or a crawler probing for files did not ask for a page, and is
        // not given one: the bare status costs no page render.
        [Fact]
        public async Task ARequestThatDidNotAskForAPageGetsTheBareStatus()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/no-such-file.php");
            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Empty(body);
        }

        // Opened by its own address with a status that is not an error, the status page would
        // otherwise answer 200 "OK" under an error message.
        [Fact]
        public async Task TheStatusPageOpenedByItsOwnAddressIsNotFound()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/StatusPage/200");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
