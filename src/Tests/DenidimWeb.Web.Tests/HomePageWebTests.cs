namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.Json;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The home page through the whole stack: the layout, the page's title and address, what the
    // page shows from the database, and what every answer of the site carries.
    public class HomePageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        // The pound sign and the multiplication sign by their numbers: typed as the signs, a
        // wrong file encoding would damage them here and in the page alike, and the two would
        // still match.
        private const char Pound = (char)163;
        private const char Times = (char)215;

        private readonly SqliteWebApplicationFactory server;

        public HomePageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task TheHomePageOpensWithItsHeadlineAndItsTitle()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/");
            var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            // One main heading, and it says what is sold: a search engine takes it as what the
            // page is about.
            Assert.Single(Regex.Matches(html, "<h1[ >]"));
            Assert.Equal("Websites, built properly. Owned outright.", TextOf(PageParts.Of(html, "h1")));

            // The title ends with the business's short name. The mark in front of it is this
            // host's: a test host is a copy, never the live site.
            Assert.Contains("<title>[DEVELOPMENT] Web Design for UK Businesses, from " + Pound + "750 - Denidim Web</title>", html);
            Assert.Contains("class=\"environment-strip\"", html);
        }

        // The lines a search result shows under the title.
        [Fact]
        public async Task TheHomePageGivesASearchEngineItsDescription()
        {
            HttpClient client = this.server.CreateClient();

            var html = WebUtility.HtmlDecode(await client.GetStringAsync("/"));

            Assert.Contains(
                "<meta name=\"description\" content=\"Websites from " + Pound + "750, booking systems, online shops and custom software for UK businesses. One fixed price in writing. Once it is paid, everything is yours.\" />",
                html);
        }

        // One address per page for a search engine, whatever a link added to it.
        [Fact]
        public async Task TheHomePageNamesItsOneAddress()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync("/?utm_source=somewhere");

            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/\" />", html);
        }

        // The business and the site for a search engine: two records, each whole JSON, and the
        // logo the business's record names is a file that answers.
        [Fact]
        public async Task TheHomePageCarriesTheBusinessAndTheSiteRecords()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync("/");
            List<JsonElement> records = Regex
                .Matches(html, "<script type=\"application/ld\\+json\">(.*?)</script>", RegexOptions.Singleline)
                .Select(match => JsonSerializer.Deserialize<JsonElement>(match.Groups[1].Value))
                .ToList();

            Assert.Equal(new[] { "Organization", "WebSite" }, records.Select(x => x.GetProperty("@type").GetString()));
            var logo = new Uri(records[0].GetProperty("logo").GetString());
            HttpResponseMessage response = await client.GetAsync(logo.AbsolutePath);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        // A row is the way from the home page to a service's own page, for a visitor and for a
        // search engine alike.
        [Fact]
        public async Task TheHomePageListsTheEightServicesWithTheirPricesAndTheirPages()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(await client.GetStringAsync("/"), "main");

            foreach (var slug in new[]
            {
                "small-business-website",
                "website-with-booking-and-quotes",
                "online-shop",
                "bespoke-booking-system",
                "google-business-profile-setup",
                "website-support",
                "local-seo",
                "social-media-management",
            })
            {
                Assert.Contains("href=\"/services/" + slug + "\"", main);
            }

            Assert.Contains("<h3>Website for a small firm</h3>", main);
            Assert.Contains("<span class=\"price\">from " + Pound + "750</span>", main);
            Assert.Contains("<span class=\"price\">" + Pound + "350</span>", main);
            Assert.Matches("<span class=\"price\">from " + Pound + "35\\s*<small>a month</small>\\s*</span>", main);
        }

        // The examples are where a visitor arrives: the second button of the first screen leads
        // down to them, each card leads to its own page, and the link under them to the list.
        [Fact]
        public async Task TheHomePageShowsTheExampleSitesAndItsSecondButtonLeadsToThem()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(await client.GetStringAsync("/"), "main");

            Assert.Contains("<a class=\"btn ghost\" href=\"#work\">See the sites</a>", main);
            Assert.DoesNotContain("See the prices", main);

            var section = Regex.Match(main, "<section class=\"part\" id=\"work\">.*?</section>", RegexOptions.Singleline).Value;
            Assert.Contains("<h2>Sites you can open and try.</h2>", section);
            Assert.Contains("<p class=\"mono\">Work · 7 sheets</p>", section);
            Assert.Contains("<div class=\"works swipe\">", section);
            Assert.Equal(7, Regex.Matches(section, "<a href=\"/work/[a-z-]+\">About this site</a>").Count);
            Assert.Matches("<a class=\"more mono\" href=\"/work\">All example sites ", section);
            Assert.Contains("an example takes no order, no booking and no payment.", section);

            // The section stands between the strip of four facts and the services.
            Assert.True(main.IndexOf("id=\"work\"", StringComparison.Ordinal) < main.IndexOf("id=\"services\"", StringComparison.Ordinal));
        }

        // The four steps of "How it goes" are the short version: the link under them leads to
        // the page with every step, so a visitor who wants the rest does not have to find it
        // in the footer.
        [Fact]
        public async Task TheFourStepsLeadToThePageWithEveryStep()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(await client.GetStringAsync("/"), "main");

            var section = Regex.Match(main, "<section class=\"part\" id=\"process\">.*?</section>", RegexOptions.Singleline).Value;
            Assert.Equal(4, Regex.Matches(section, "<li>").Count);
            Assert.Matches("<a class=\"more mono\" href=\"/how-it-works\">See every step ", section);
        }

        // With no example to show, the section is left off and the button leads to the prices,
        // so that it never points at a part of the page that is not there.
        [Fact]
        public async Task WithNoExampleTheSecondButtonLeadsToThePrices()
        {
            // A host of its own: the change must not reach the other tests of this class.
            using var own = new SqliteWebApplicationFactory();
            HttpClient client = own.CreateClient();

            using (IServiceScope scope = own.Services.CreateScope())
            {
                ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                await database.PortfolioProjects.ForEachAsync(x => x.IsVisible = false);
                await database.SaveChangesAsync();
            }

            var main = PageParts.Of(await client.GetStringAsync("/"), "main");

            Assert.Contains("<a class=\"btn ghost\" href=\"#services\">See the prices</a>", main);
            Assert.DoesNotContain("id=\"work\"", main);
            Assert.Contains("id=\"services\"", main);
        }

        // The page's sentences name prices. Typed into the page, they would go on saying the
        // old price after it was changed in the admin panel.
        [Fact]
        public async Task APriceChangedInTheDatabaseChangesInThePagesSentences()
        {
            // A host of its own: the change must not reach the other tests of this class.
            using var own = new SqliteWebApplicationFactory();
            HttpClient client = own.CreateClient();

            using (IServiceScope scope = own.Services.CreateScope())
            {
                ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                Service website = await database.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                website.Price = 900;

                await database.SaveChangesAsync();
            }

            var main = PageParts.Of(await client.GetStringAsync("/"), "main");

            Assert.Contains("Websites from " + Pound + "900, booking systems", main);
            Assert.Contains("3 " + Times + " " + Pound + "300", main);
            Assert.Contains("For a " + Pound + "900 website.", main);
            Assert.Contains("you pay " + Pound + "1,600, not " + Pound + "2,500.", main);
            Assert.DoesNotContain(Pound + "750", main);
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

        // The notice names the count of visits beside the cookies, and leads to the page that
        // says which cookies, what is counted, and has the switch.
        [Fact]
        public async Task TheCookieNoticeNamesTheCountAndLinksToTheCookiesPage()
        {
            HttpClient client = this.server.CreateClient();

            Match notice = Regex.Match(await client.GetStringAsync("/"), "id=\"cookieConsent\"[^>]*>(.*?)</div>", RegexOptions.Singleline);

            Assert.True(notice.Success, "The page has no cookie notice.");
            Assert.Contains("<span>We only use essential cookies and count visits as plain numbers.</span>", notice.Groups[1].Value);
            Assert.Contains("<a href=\"" + SiteAddresses.Cookies + "\">Details</a>", notice.Groups[1].Value);
        }

        // The words of a piece of a page as a reader gets them: no tags, one space between words.
        private static string TextOf(string html)
        {
            return Regex.Replace(Regex.Replace(html, "<[^>]+>", " "), "\\s+", " ").Trim();
        }
    }
}
