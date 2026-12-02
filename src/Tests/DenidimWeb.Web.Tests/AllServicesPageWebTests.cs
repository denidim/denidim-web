namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The list of all the services through the whole stack.
    public class AllServicesPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/services";

        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the page alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly SqliteWebApplicationFactory server;

        public AllServicesPageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task ThePageOpensWithItsHeadingItsTitleAndItsDescription()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync(Address);
            var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            // One main heading, and it has the words of the search the page answers.
            Assert.Single(Regex.Matches(html, "<h1[ >]"));
            Assert.Equal("Web design services for small firms.", TextOf(PageParts.Of(html, "h1")));

            // The title is the whole of it: nothing follows what is sold and for whom. The
            // mark in front is this host's.
            Assert.Contains("<title>[DEVELOPMENT] Websites, Shops and Booking Systems for Small UK Firms</title>", html);
            Assert.Contains("<meta name=\"description\" content=\"Websites from " + Pound + "750, websites with booking, online shops and custom systems", html);
        }

        // One address per page for a search engine, whatever a link added to it.
        [Fact]
        public async Task ThePageNamesItsOneAddress()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync(Address + "?utm_source=somewhere");

            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost" + Address + "\" />", html);
        }

        // On a phone the head of the page is the whole first screen. It has to say what is
        // sold, from what price, and carry the button, in that order, before anything else.
        [Fact]
        public async Task TheHeadOfThePageSaysWhatIsSoldFromWhatPriceAndHasTheButton()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(await client.GetStringAsync(Address), "main");

            int heading = main.IndexOf("<h1", StringComparison.Ordinal);
            int price = main.IndexOf("Websites from " + Pound + "750", StringComparison.Ordinal);
            int button = main.IndexOf("class=\"btn\" href=\"/free-homepage-design\"", StringComparison.Ordinal);
            int list = main.IndexOf("class=\"rows\"", StringComparison.Ordinal);

            Assert.True(heading >= 0 && price > heading, "The price is not under the heading.");
            Assert.True(button > price, "The button is not under the price.");
            Assert.True(list > button, "The list of services is not under the button.");

            // The second button leads to every price in one list.
            Assert.Contains("class=\"btn ghost\" href=\"/pricing\"", main);
        }

        // The way back up from the page. Its last step is the page itself, so it is no link.
        [Fact]
        public async Task ThePageCarriesItsBreadcrumbs()
        {
            HttpClient client = this.server.CreateClient();

            var trail = PageParts.Of(PageParts.Of(await client.GetStringAsync(Address), "main"), "nav");

            Assert.Contains("aria-label=\"Breadcrumb\"", trail);
            Assert.Contains("<a href=\"/\">Home</a>", trail);
            Assert.Contains("<li aria-current=\"page\">Services</li>", trail);
        }

        // The page is the way to every service's own page, for a visitor and for a search
        // engine alike: the breadcrumbs of each of those pages lead back here.
        [Fact]
        public async Task ThePageListsTheEightServicesWithTheirPricesAndTheirPages()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(await client.GetStringAsync(Address), "main");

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

            Assert.Contains("<h3>Custom system</h3>", main);
            Assert.Contains("<span class=\"price\">from " + Pound + "5,000</span>", main);
            Assert.Matches("<span class=\"price\">" + Pound + "240\\s*<small>a month</small>\\s*</span>", main);
        }

        // The page's sentences name prices and what moving up costs. Typed into the page, they
        // would go on saying the old sums after a price was changed in the admin panel.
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

                Service businessOnline = await database.Services.SingleAsync(x => x.Slug == ServiceSlugs.BusinessOnline);
                businessOnline.Price = 400;

                await database.SaveChangesAsync();
            }

            var main = PageParts.Of(await client.GetStringAsync(Address), "main");

            Assert.Contains("Websites from " + Pound + "900, websites with booking from " + Pound + "2,500", main);
            Assert.Contains("<span class=\"price\">" + Pound + "400 off</span>", main);
            Assert.Contains("<span class=\"price\">" + Pound + "1,600</span>", main);
            Assert.Contains("<span class=\"price\">" + Pound + "2,100</span>", main);
            Assert.DoesNotContain(Pound + "750", main);
        }

        // The words of a piece of a page as a reader gets them: no tags, one space between words.
        private static string TextOf(string html)
        {
            return Regex.Replace(Regex.Replace(html, "<[^>]+>", " "), "\\s+", " ").Trim();
        }
    }
}
