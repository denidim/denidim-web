namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Xunit;

    // The page of every step of a job through the whole stack.
    public class HowItWorksPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/how-it-works";

        private const char Pound = (char)163;

        private readonly SqliteWebApplicationFactory server;

        public HowItWorksPageWebTests(SqliteWebApplicationFactory server)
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
            Assert.Contains("From the first message to a site that's yours.", PageParts.Of(html, "h1"));
            Assert.Contains("<title>[DEVELOPMENT] How It Works - Denidim Web Services</title>", html);
            Assert.Contains("<meta name=\"description\" content=\"How a website from Denidim Web Services comes together:", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/how-it-works\" />", html);
            Match trail = Regex.Match(html, "aria-label=\"Breadcrumb\">(.*?)</nav>", RegexOptions.Singleline);
            Assert.True(trail.Success, "The page has no breadcrumbs.");
            Assert.Contains("How it goes", trail.Groups[1].Value);
        }

        [Fact]
        public async Task TheTenStepsAndTheBiggerJobsNameThePricesFromTheDatabase()
        {
            HttpClient client = this.server.CreateClient();

            var html = WebUtility.HtmlDecode(await client.GetStringAsync(Address));
            var main = PageParts.Of(html, "main");

            Match steps = Regex.Match(main, "<ol class=\"steps long\">(.*?)</ol>", RegexOptions.Singleline);
            Assert.True(steps.Success, "The page has no long list of steps.");
            Assert.Equal(10, Regex.Matches(steps.Groups[1].Value, "<li>").Count);

            foreach (string price in new[] { "250", "35", "2,500", "3,000", "500", "1,750", "350" })
            {
                Assert.Contains(Pound + price, main);
            }

            Assert.Contains("href=\"/terms\"", main);
            Assert.Contains("href=\"/pricing\"", main);
            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
            Assert.DoesNotMatch("\\bAI\\b", main);
        }
    }
}
