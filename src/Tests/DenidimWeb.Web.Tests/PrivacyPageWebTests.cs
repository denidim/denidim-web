namespace DenidimWeb.Web.Tests
{
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Common;

    using Xunit;

    // The privacy page through the whole stack.
    public class PrivacyPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/privacy";

        private readonly SqliteWebApplicationFactory server;

        public PrivacyPageWebTests(SqliteWebApplicationFactory server)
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
            Assert.Contains("What we do with your details.", PageParts.Of(html, "h1"));
            Assert.Contains("<title>[DEVELOPMENT] Privacy - Denidim Web Services</title>", html);
            Assert.Contains("<meta name=\"description\" content=\"What Denidim Web Services does with the details you send", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/privacy\" />", html);
            Match trail = Regex.Match(html, "aria-label=\"Breadcrumb\">(.*?)</nav>", RegexOptions.Singleline);
            Assert.True(trail.Success, "The page has no breadcrumbs.");
            Assert.Contains("Privacy", trail.Groups[1].Value);
        }

        // Eight clauses, the contact details from the one place they are written, and nothing
        // left of the marks the words were written with.
        [Fact]
        public async Task TheEightClausesNameOurContactDetailsAndWhereToComplain()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync(Address)), "main");

            Assert.Equal(8, Regex.Matches(main, "<h2>[^<]+</h2>\\s*<div class=\"clause-body\">").Count);
            Assert.Contains("href=\"mailto:" + GlobalConstants.ContactEmail + "\"", main);
            Assert.Contains("href=\"tel:" + GlobalConstants.ContactPhoneNumber + "\"", main);
            Assert.Contains(GlobalConstants.ContactPhoneText, main);
            Assert.Contains("href=\"https://ico.org.uk\"", main);
            Assert.Contains("href=\"https://www.cloudflare.com/turnstile-privacy-policy/\"", main);
            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
            Assert.DoesNotMatch("\\bAI\\b", main);
        }

        // The admin panel marks an enquiry kept longer than this number. Typed into the page, a
        // change to it would leave the page promising one time and the panel keeping another.
        [Fact]
        public async Task ThePageSaysHowLongAnEnquiryIsKeptFromTheOneNumber()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync(Address)), "main");

            Assert.Contains("<dd>" + EnquiryRules.KeepMonths + " months after we last hear from you, unless it turns into a job.</dd>", main);
        }

        // The count of visits is named on the page from the commit that starts it, with the way
        // to switch it off: the law's exception for counting asks for both.
        [Fact]
        public async Task ThePageNamesTheCountOfVisitsAndLinksToTheSwitch()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync(Address)), "main");

            Assert.Contains("We also count visits, as plain numbers that say nothing about you.", main);
            Assert.Contains("<dt>Counting visits</dt>", main);
            Assert.Contains("<a href=\"" + SiteAddresses.CountSwitch + "\">cookies page</a>", main);
            Assert.Contains("<dt>The count of visits</dt>", main);
            Assert.DoesNotContain("has no analytics", main);
        }
    }
}
