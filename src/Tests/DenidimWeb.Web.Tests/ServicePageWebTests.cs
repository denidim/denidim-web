namespace DenidimWeb.Web.Tests
{
    using System;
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

    // The page of a service through the whole stack. Looked at closely on the service it was
    // first built on, the website with booking and quotes; the others that have their texts
    // are opened on the same page further down.
    public class ServicePageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/services/website-with-booking-and-quotes";

        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the page alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly SqliteWebApplicationFactory server;

        public ServicePageWebTests(SqliteWebApplicationFactory server)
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
            Assert.Equal("Website with booking and quotes.", TextOf(PageParts.Of(html, "h1")));

            // The title is the whole of it: nothing follows what is sold and its price. The
            // mark in front is this host's.
            Assert.Contains("<title>[DEVELOPMENT] Website with Online Booking and a Quote Calculator from " + Pound + "2,500</title>", html);
            Assert.Contains(
                "<meta name=\"description\" content=\"A website where your customers book a free hour or get a price online, from " + Pound + "2,500. Up to 15 pages, and a panel where you see every booking.\" />",
                html);
        }

        // One address per page for a search engine, whatever a link added to it.
        [Fact]
        public async Task ThePageNamesItsOneAddress()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync(Address + "?utm_source=somewhere");

            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost" + Address + "\" />", html);
        }

        // On a phone the head of the page is the whole first screen. It has to say what the
        // service is, what it costs and carry the button, in that order, before anything else.
        [Fact]
        public async Task TheHeadOfThePageSaysWhatItIsWhatItCostsAndHasTheButton()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(await client.GetStringAsync(Address), "main");

            int heading = main.IndexOf("<h1", StringComparison.Ordinal);
            int price = main.IndexOf("<span class=\"price\">from " + Pound + "2,500</span>", StringComparison.Ordinal);
            int button = main.IndexOf("class=\"btn\" href=\"/free-homepage-design\"", StringComparison.Ordinal);
            int facts = main.IndexOf("class=\"block\"", StringComparison.Ordinal);

            Assert.True(heading >= 0 && price > heading, "The price is not under the heading.");
            Assert.True(button > price, "The button is not under the price.");
            Assert.True(facts > button, "The strip of facts is not under the button.");
            Assert.Matches("Services . 02 of 08", main);
        }

        // The way back up from the page, for a visitor and for a search engine.
        [Fact]
        public async Task ThePageCarriesItsBreadcrumbs()
        {
            HttpClient client = this.server.CreateClient();

            var trail = PageParts.Of(PageParts.Of(await client.GetStringAsync(Address), "main"), "nav");

            Assert.Contains("aria-label=\"Breadcrumb\"", trail);
            Assert.Contains("<a href=\"/\">Home</a>", trail);
            Assert.Contains("<a href=\"/services\">Services</a>", trail);
            Assert.Contains("<li aria-current=\"page\">Website with booking and quotes</li>", trail);
        }

        // The trail a search engine reads is the one the visitor sees, and it is there once.
        [Fact]
        public async Task ThePageCarriesOneBreadcrumbRecordOfItsTrail()
        {
            HttpClient client = this.server.CreateClient();

            var html = await client.GetStringAsync(Address);
            JsonElement record = Assert.Single(
                Regex.Matches(html, "<script type=\"application/ld\\+json\">(.*?)</script>", RegexOptions.Singleline)
                    .Select(match => JsonSerializer.Deserialize<JsonElement>(match.Groups[1].Value)),
                x => x.GetProperty("@type").GetString() == "BreadcrumbList");
            var shown = Regex.Matches(PageParts.Of(PageParts.Of(html, "main"), "nav"), "<li[^>]*>(?:<a [^>]*>)?([^<]+)")
                .Select(match => match.Groups[1].Value);

            Assert.Equal(
                new[] { "Home", "Services", "Website with booking and quotes" },
                record.GetProperty("itemListElement").EnumerateArray().Select(x => x.GetProperty("name").GetString()));
            Assert.Equal(new[] { "Home", "Services", "Website with booking and quotes" }, shown);
        }

        [Fact]
        public async Task ThePageShowsTheBlocksOfTheServiceWithEveryPriceInItsPlace()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(await client.GetStringAsync(Address), "main");

            // The strip of facts.
            Assert.Contains("<strong>3 to 4 weeks</strong>", main);
            Assert.Contains("<p>Then " + Pound + "80 a month.</p>", main);
            Assert.Contains("<strong>" + Pound + "1,750</strong><p>From a " + Pound + "750 website, within 12 months.</p>", main);

            // The example under its own heading: three steps, each with its drawing.
            Assert.Contains("<h2>How your customer uses it.</h2>", main);
            Assert.Matches("Example . an alloy wheel workshop", main);
            Assert.Equal(3, Regex.Matches(main, "<svg class=\"draw\"").Count);
            Assert.Contains("<b>3</b><span>The workshop gets an email and sees the booking in its panel.</span>", main);

            // What is in it, with the point that leads to the service before and the two to
            // choose from; the button in the head leads down here.
            Assert.Contains("href=\"#included\"", main);
            Assert.Contains("id=\"included\"", main);
            Assert.Contains("<h3>Up to 15 pages</h3>", main);
            Assert.Matches("<a href=\"/services/small-business-website\">See service 01 ", main);
            Assert.Contains("<span class=\"mono\">Either</span><h4>Booking</h4>", main);
            Assert.Contains("<span class=\"mono\">Or</span><h4>A quote calculator</h4>", main);

            // What is not in it: the add-ons with their prices, then the rest in a sentence.
            Assert.Contains("<li><span>Invoices as PDF, sent by email</span><span class=\"price\">from " + Pound + "500</span></li>", main);
            Assert.Contains("Also not in it: a custom logo, photography and the domain", main);

            // The ladder, each neighbour leading to its own page.
            Assert.Matches("01 . The step before", main);
            Assert.Contains("<h3><a href=\"/services/small-business-website\">Website for a small firm</a></h3>", main);
            Assert.Matches("04 . The step after", main);
            Assert.Contains("<h3><a href=\"/services/bespoke-booking-system\">Custom system</a></h3>", main);
            Assert.Contains("you pay only the difference, " + Pound + "1,750.", main);

            // The call the page ends with.
            Assert.Contains("<span class=\"mono\">Website with booking and quotes from " + Pound + "2,500</span>", main);

            // No mark is left for a visitor to read.
            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
        }

        // The page's sentences and its title name prices. Kept as numbers in the texts, they
        // would go on saying the old price after it was changed in the admin panel.
        [Fact]
        public async Task APriceChangedInTheDatabaseChangesInThePagesSentencesAndItsTitle()
        {
            // A host of its own: the change must not reach the other tests of this class.
            using var own = new SqliteWebApplicationFactory();
            HttpClient client = own.CreateClient();

            using (IServiceScope scope = own.Services.CreateScope())
            {
                ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                Service website = await database.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                website.Price = 900;

                Service booking = await database.Services.SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);
                booking.Price = 2600;

                await database.SaveChangesAsync();
            }

            var html = WebUtility.HtmlDecode(await client.GetStringAsync(Address));

            Assert.Contains("a Quote Calculator from " + Pound + "2,600</title>", html);
            Assert.Contains("From a " + Pound + "900 website, within 12 months.", html);
            Assert.Contains("you pay only the difference, " + Pound + "1,700.", html);
            Assert.DoesNotContain(Pound + "2,500", html);
            Assert.DoesNotContain(Pound + "1,750", html);
        }

        // The one view is the page of every service. Each service that has its texts opens on
        // it with its own number and heading, and with every price written over its mark: a
        // mark the service has no price for, such as the price of a step before the first
        // step, would stay on the page for a visitor to read.
        [Theory]
        [InlineData("/services/small-business-website", "01", "A website for your small business.")]
        [InlineData("/services/online-shop", "03", "An online shop for your small business.")]
        [InlineData("/services/google-business-profile-setup", "05", "Your business online: Google profile, email and legal pages.")]
        [InlineData("/services/bespoke-booking-system", "04", "A bespoke system, built around the way your firm works.")]
        [InlineData("/services/website-support", "06", "Monthly website support and maintenance.")]
        [InlineData("/services/local-seo", "07", "Local SEO for trades and local firms.")]
        [InlineData("/services/social-media-management", "08", "Social media for local firms.")]
        public async Task EveryServiceWithItsTextsOpensOnTheSamePage(string address, string number, string heading)
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync(address);
            var main = PageParts.Of(WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()), "main");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(heading, TextOf(PageParts.Of(main, "h1")));
            Assert.Matches("Services . " + number + " of 08", main);
            Assert.Contains("id=\"included\"", main);
            Assert.DoesNotMatch("\\{[a-z-]+\\}", main);
        }

        // The custom system is a different job for every firm: its page shows three jobs with
        // their sums in place of one example, and how it is sold, with the price of the written
        // description read from the service's row.
        [Fact]
        public async Task ThePageOfTheCustomSystemShowsItsExamplesAndHowItIsSold()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync("/services/bespoke-booking-system")), "main");

            Assert.Equal(3, Regex.Matches(Piece(main, "<ul class=\"cases\">", "</ul>"), "<li>").Count);
            Assert.Contains("<span class=\"mono\">A firm that keeps its orders in Excel</span>", main);
            Assert.Contains("<span class=\"price\">from " + Pound + "5,000 to " + Pound + "8,000</span>", main);

            Assert.Equal(4, Regex.Matches(Piece(main, "<ol class=\"steps\">", "</ol>"), "<li>").Count);
            Assert.Contains("It costs " + Pound + "500, and that comes off the price if you go ahead.", main);

            // It has no example in steps, so the block of one is left off.
            Assert.DoesNotContain("class=\"walk\"", main);

            // The top of the ladder: a step before it and none after.
            Assert.Matches("02 . The step before", main);
            Assert.DoesNotContain("The step after", main);
        }

        // The three levels are rows with prices of their own, and this is the one page that
        // lists them.
        [Fact]
        public async Task ThePageOfTheMonthlySupportShowsTheThreeLevelsWithTheirPrices()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync("/services/website-support")), "main");

            Assert.Contains("<h3>A small website</h3>", main);
            Assert.Contains("<span class=\"price\">" + Pound + "35<small>a month</small></span>", main);
            Assert.Contains("<span class=\"price\">" + Pound + "80<small>a month</small></span>", main);
            Assert.Contains("<span class=\"price\">from " + Pound + "150<small>a month</small></span>", main);
            Assert.Equal(3, Regex.Matches(Piece(main, "<ul class=\"cases\">", "</ul>"), "<li>").Count);

            // An hour of extra work is a price of ours too, read from the service's row.
            Assert.Contains(Pound + "60 an hour.", main);

            // A service done every month stands on no ladder.
            Assert.DoesNotContain("class=\"ladder\"", main);
        }

        // What is done in the first month and what in the months after it, each in a box of
        // its own under the point.
        [Theory]
        [InlineData("/services/local-seo", "Month 1", "Months 2 to 6")]
        [InlineData("/services/social-media-management", "Month 1", "Every month")]
        public async Task AMonthlyServiceShowsWhatIsDoneWhen(string address, string first, string then)
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync(address)), "main");

            Assert.Contains("<h2>How it works for you.</h2>", main);
            Assert.Contains("<span class=\"mono\">" + first + "</span>", main);
            Assert.Contains("<span class=\"mono\">" + then + "</span>", main);
        }

        // Each service leads to the example sites that show it and to the kinds of business it
        // suits, after the rest of the page. A service no example shows has no heading of
        // examples, and keeps the line of its kinds.
        [Theory]
        [InlineData("small-business-website", "zorie-immersive-studio topcoat-and-tea", "tradesmen plumbers garages carpet-cleaners salons artists consultancies")]
        [InlineData("website-with-booking-and-quotes", "three-ramps-garage brightpile-carpet-cleaning", "tradesmen plumbers garages carpet-cleaners salons")]
        [InlineData("online-shop", "pitch-circle-wheels deyana-art", "shops artists")]
        [InlineData("bespoke-booking-system", "plumbing-handyman-surrey", "tradesmen plumbers")]
        [InlineData("google-business-profile-setup", "", "tradesmen plumbers garages carpet-cleaners salons")]
        [InlineData("website-support", "", "shops consultancies")]
        [InlineData("local-seo", "", "tradesmen plumbers garages carpet-cleaners")]
        [InlineData("social-media-management", "", "salons shops artists")]
        public async Task EveryServiceLeadsToItsExamplesAndItsKinds(string slug, string examples, string kinds)
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(WebUtility.HtmlDecode(await client.GetStringAsync("/services/" + slug)), "main");

            string line = Piece(main, "<nav class=\"kinds mono\"", "</nav>");
            Assert.Equal(
                kinds.Split(' '),
                Regex.Matches(line, "<a href=\"/websites-for/([a-z-]+)\">").Select(x => x.Groups[1].Value));
            Assert.Equal(
                examples.Split(' ', StringSplitOptions.RemoveEmptyEntries),
                Regex.Matches(main, "<a href=\"/work/([a-z-]+)\">About this site</a>").Select(x => x.Groups[1].Value));

            if (examples.Length > 0)
            {
                Assert.Contains("<h2>See it working.</h2>", main);
                Assert.Contains("<p class=\"mono\">Example sites</p>", main);
            }
            else
            {
                Assert.DoesNotContain("See it working.", main);
                Assert.DoesNotContain("class=\"works\"", main);
            }

            // The block comes after what is in the price, and before the call.
            Assert.True(main.IndexOf("id=\"included\"", StringComparison.Ordinal) < main.IndexOf(line, StringComparison.Ordinal));
            Assert.True(main.IndexOf(line, StringComparison.Ordinal) < main.IndexOf("class=\"call\"", StringComparison.Ordinal));
        }

        // An address no service has answers "not found". So does the address of a service
        // whose page has no texts, which the tests of the service look at.
        [Fact]
        public async Task AnAddressWithNoPageBehindItAnswersNotFound()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync("/services/no-such-service");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // The first piece of a page from one mark to the next, or nothing when it is not there.
        private static string Piece(string html, string from, string to)
        {
            return Regex.Match(html, Regex.Escape(from) + ".*?" + Regex.Escape(to), RegexOptions.Singleline).Value;
        }

        // The words of a piece of a page as a reader gets them: no tags, one space between words.
        private static string TextOf(string html)
        {
            return Regex.Replace(Regex.Replace(html, "<[^>]+>", " "), "\\s+", " ").Trim();
        }
    }
}
