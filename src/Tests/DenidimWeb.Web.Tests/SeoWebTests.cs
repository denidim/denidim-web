namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using Xunit;

    // What a search engine reads before it reads any page: the list of pages and the note that
    // says where that list is.
    public class SeoWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public SeoWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // The pages with an address of their own in the code. A page kept in the database
        // joins the list when the sitemap is built from the data.
        [Fact]
        public async Task TheSitemapListsThePagesWithAnAddressOfTheirOwnInTheCode()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/sitemap.xml");
            var xml = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/xml", response.Content.Headers.ContentType.MediaType);
            Assert.Contains("<loc>http://localhost/</loc>", xml);
            Assert.Contains("<loc>http://localhost/services</loc>", xml);
            Assert.Contains("<loc>http://localhost/pricing</loc>", xml);
            Assert.Contains("<loc>http://localhost/work</loc>", xml);
            Assert.Contains("<loc>http://localhost/about</loc>", xml);
            Assert.Contains("<loc>http://localhost/how-it-works</loc>", xml);
            Assert.Contains("<loc>http://localhost/faq</loc>", xml);
            Assert.Contains("<loc>http://localhost/terms</loc>", xml);
            Assert.Contains("<loc>http://localhost/privacy</loc>", xml);
            Assert.Contains("<loc>http://localhost/cookies</loc>", xml);
            Assert.Contains("<loc>http://localhost/free-homepage-design</loc>", xml);
            Assert.Contains("<loc>http://localhost/contact</loc>", xml);
        }

        [Fact]
        public async Task RobotsTxtPointsAtTheLiveSitesSitemap()
        {
            HttpClient client = this.server.CreateClient();

            var robots = await client.GetStringAsync("/robots.txt");

            Assert.Contains("Sitemap: https://denidimweb.co.uk/sitemap.xml", robots);
        }
    }
}
