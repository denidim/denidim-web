namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Mvc.Testing;

    using Xunit;

    // The cookies page through the whole stack, and the promise it makes: it names every cookie
    // the site sets.
    public class CookiesPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/cookies";

        private readonly SqliteWebApplicationFactory server;

        public CookiesPageWebTests(SqliteWebApplicationFactory server)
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
            Assert.Contains("Only the cookies the site needs.", PageParts.Of(html, "h1"));
            Assert.Contains("<title>[DEVELOPMENT] Cookies - Denidim Web Services</title>", html);
            Assert.Contains("<meta name=\"description\" content=\"The few cookies the Denidim Web Services website sets,", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/cookies\" />", html);
            Match trail = Regex.Match(html, "aria-label=\"Breadcrumb\">(.*?)</nav>", RegexOptions.Singleline);
            Assert.True(trail.Success, "The page has no breadcrumbs.");
            Assert.Contains("Cookies", trail.Groups[1].Value);
        }

        [Fact]
        public async Task TheFourClausesNameTheFiveCookiesAndLinkToPrivacy()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync(Address)), "main");

            Assert.Equal(4, Regex.Matches(main, "<h2>[^<]+</h2>\\s*<div class=\"clause-body\">").Count);
            Assert.Equal(
                new[] { SiteCookies.Consent, SiteCookies.AntiforgeryStart, SiteCookies.TempData, SiteCookies.SignIn, SiteCookies.CountMark },
                NamesOn(main));
            Assert.Matches("<li id=\"" + SiteAddresses.CountSwitchId + "\">\\s*<h2>Counting visits\\.</h2>", main);
            Assert.Contains("<button class=\"btn ghost\" type=\"submit\">Don't count my visits</button>", main);
            Assert.Contains("href=\"" + SiteAddresses.Privacy + "\"", main);
            Assert.Contains("href=\"https://www.cloudflare.com/turnstile-privacy-policy/\"", main);
            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
            Assert.DoesNotMatch("\\bAI\\b", main);
        }

        // A visitor's whole way through the site: a page, a form, the form sent, the thanks after
        // it, and the switch that leaves the browser out of the count of visits. Every cookie the
        // site sets on the way has to be on the cookies page, so a cookie that nobody wrote down
        // there fails the build. A cookie whose name ends in a code is named there by how it
        // starts.
        [Fact]
        public async Task EveryCookieTheSiteSetsIsNamedOnTheCookiesPage()
        {
            HttpClient client = this.server.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            var set = new HashSet<string>();

            HttpResponseMessage home = await client.GetAsync("/");
            set.UnionWith(CookiesSetBy(home));

            // The consent cookie is written in the browser by site.js, from the notice's button.
            Match consent = Regex.Match(await home.Content.ReadAsStringAsync(), "data-cookie-string=\"([^\"=]+)=");
            Assert.True(consent.Success, "The cookie notice carries no consent cookie.");
            set.Add(WebUtility.HtmlDecode(consent.Groups[1].Value));

            set.UnionWith(CookiesSetBy(await client.GetAsync(SiteAddresses.Contact)));
            HttpResponseMessage sent = await FormPages.PostAsync(client, SiteAddresses.Contact, ValidContactForm());
            set.UnionWith(CookiesSetBy(sent));
            Assert.Equal(HttpStatusCode.Redirect, sent.StatusCode);
            set.UnionWith(CookiesSetBy(await client.GetAsync(sent.Headers.Location)));
            set.UnionWith(CookiesSetBy(await FormPages.PostAsync(client, Address, SiteAddresses.CountOff, new Dictionary<string, string>())));

            // The way did set the cookies a visitor gets, so the check below is not empty.
            Assert.Contains(SiteCookies.Consent, set);
            Assert.Contains(SiteCookies.TempData, set);
            Assert.Contains(SiteCookies.CountMark, set);
            Assert.Contains(set, name => name.StartsWith(SiteCookies.AntiforgeryStart, System.StringComparison.Ordinal));

            List<string> named = NamesOn(PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync(Address)), "main"));
            foreach (string name in set)
            {
                Assert.True(
                    named.Any(start => name.StartsWith(start, System.StringComparison.Ordinal)),
                    "The site sets the cookie " + name + ", and the cookies page does not name it.");
            }
        }

        private static IEnumerable<string> CookiesSetBy(HttpResponseMessage response)
        {
            if (!response.Headers.TryGetValues("Set-Cookie", out IEnumerable<string> cookies))
            {
                return Enumerable.Empty<string>();
            }

            return cookies.Select(cookie => cookie.Substring(0, cookie.IndexOf('=')));
        }

        // The names in the table of the cookies page, in its order.
        private static List<string> NamesOn(string main)
        {
            return Regex.Matches(main, "<td><code>([^<]+)</code>")
                .Select(match => match.Groups[1].Value)
                .ToList();
        }

        private static Dictionary<string, string> ValidContactForm()
        {
            return new Dictionary<string, string>
            {
                ["Form.Name"] = "Sam Taylor",
                ["Form.Email"] = "cookies@example.com",
                ["Form.Phone"] = "07700 900123",
                ["Form.Message"] = "Which cookies does the site set?",
                ["Form.HeardAbout"] = string.Empty,
            };
        }
    }
}
