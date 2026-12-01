namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using Xunit;

    // The home page through the whole stack: the layout, the page's title and address, and what
    // every answer of the site carries.
    public class HomePageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public HomePageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task TheHomePageOpensAndNamesTheBusiness()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/");
            var html = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("<h1>Denidim Web Services</h1>", html);

            // The home page's title says it all and takes no ending. The mark in front of it is
            // this host's: a test host is a copy, never the live site.
            Assert.Contains("<title>[DEVELOPMENT] Denidim Web Services</title>", html);
            Assert.Contains("class=\"environment-strip\"", html);
        }

        // One address per page for a search engine, whatever a link added to it.
        [Fact]
        public async Task TheHomePageNamesItsOneAddress()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync("/?utm_source=somewhere");

            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/\" />", html);
        }

        [Theory]
        [InlineData("/")]
        [InlineData("/css/base/base.css")]
        [InlineData("/no-such-page")]
        public async Task EveryAnswerCarriesTheSecurityHeaders(string address)
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync(address);

            Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
            Assert.Equal("strict-origin-when-cross-origin", Assert.Single(response.Headers.GetValues("Referrer-Policy")));
            Assert.Equal("SAMEORIGIN", Assert.Single(response.Headers.GetValues("X-Frame-Options")));
            Assert.Equal("same-origin", Assert.Single(response.Headers.GetValues("Cross-Origin-Opener-Policy")));
        }

        [Fact]
        public async Task TheCookieNoticeIsShownUntilItIsAccepted()
        {
            HttpClient client = this.server.CreateClient();

            var firstVisit = await client.GetStringAsync("/");
            Assert.Contains("id=\"cookieConsent\"", firstVisit);

            // What pressing OK stores, as the browser sends it back on the next page.
            using var request = new HttpRequestMessage(HttpMethod.Get, "/");
            request.Headers.Add("Cookie", ".AspNet.Consent=yes");
            HttpResponseMessage response = await client.SendAsync(request);
            var afterAccepting = await response.Content.ReadAsStringAsync();

            Assert.DoesNotContain("id=\"cookieConsent\"", afterAccepting);
        }
    }
}
