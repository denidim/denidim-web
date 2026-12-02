namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The list of prices through the whole stack.
    public class PricingPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/pricing";

        // The pound sign and the multiplication sign by their numbers: typed as the signs, a
        // wrong file encoding would damage them here and in the page alike, and the two would
        // still match.
        private const char Pound = (char)163;
        private const char Times = (char)215;

        private readonly SqliteWebApplicationFactory server;

        public PricingPageWebTests(SqliteWebApplicationFactory server)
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
            Assert.Equal("Website prices, in one list.", TextOf(PageParts.Of(html, "h1")));

            // The title is the whole of it: nothing follows what the page lists. The mark in
            // front is this host's.
            Assert.Contains("<title>[DEVELOPMENT] Website Prices: Every Service and Add-on in One List</title>", html);
            Assert.Contains("<meta name=\"description\" content=\"Every price in one list: websites from " + Pound + "750, ", html);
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
        // page lists, where the prices start, and carry the button, in that order.
        [Fact]
        public async Task TheHeadOfThePageSaysWhatItListsWhereThePricesStartAndHasTheButton()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(await client.GetStringAsync(Address), "main");

            int heading = main.IndexOf("<h1", StringComparison.Ordinal);
            int price = main.IndexOf("A website starts at " + Pound + "750.", StringComparison.Ordinal);
            int button = main.IndexOf("class=\"btn\" href=\"/free-homepage-design\"", StringComparison.Ordinal);
            int list = main.IndexOf("class=\"rows\"", StringComparison.Ordinal);

            Assert.True(heading >= 0 && price > heading, "The price is not under the heading.");
            Assert.True(button > price, "The button is not under the price.");
            Assert.True(list > button, "The list of services is not under the button.");

            // The second button leads down to the add-ons.
            Assert.Contains("href=\"#add-ons\"", main);
            Assert.Contains("id=\"add-ons\"", main);
        }

        // The way back up from the page. Its last step is the page itself, so it is no link.
        [Fact]
        public async Task ThePageCarriesItsBreadcrumbs()
        {
            HttpClient client = this.server.CreateClient();

            var trail = PageParts.Of(PageParts.Of(await client.GetStringAsync(Address), "main"), "nav");

            Assert.Contains("aria-label=\"Breadcrumb\"", trail);
            Assert.Contains("<a href=\"/\">Home</a>", trail);
            Assert.Contains("<li aria-current=\"page\">Pricing</li>", trail);
        }

        // "Every service and add-on in one list" is what the title promises a searcher.
        [Fact]
        public async Task ThePageListsEveryServiceEveryLevelOfSupportAndEveryAddOnWithItsPrice()
        {
            HttpClient client = this.server.CreateClient();

            var main = PageParts.Of(await client.GetStringAsync(Address), "main");

            // The eight services, each a link to its page.
            Assert.Equal(8, Regex.Matches(main, "href=\"/services/[a-z-]+\"").Count);
            Assert.Contains("<span class=\"price\">from " + Pound + "750</span>", main);
            Assert.Matches("<span class=\"price\">" + Pound + "180\\s*<small>a month</small>\\s*</span>", main);

            // The three levels of the monthly support.
            Assert.Contains("<h3>A small website</h3>", main);
            Assert.Contains("<span class=\"price\">" + Pound + "35<small>a month</small></span>", main);
            Assert.Contains("<span class=\"price\">" + Pound + "80<small>a month</small></span>", main);
            Assert.Contains("<span class=\"price\">from " + Pound + "150<small>a month</small></span>", main);

            // The eleven add-ons, each with what it goes with.
            string addOns = main.Substring(main.IndexOf("id=\"add-ons\"", StringComparison.Ordinal));
            Assert.Equal(11, Regex.Matches(addOns, "<span class=\"mono\">For</span>").Count);
            Assert.Contains("<h3>Discount codes</h3>", addOns);
            Assert.Matches("<span class=\"mono\">For</span> Website with booking and quotes, Online shop</p>\\s*<span class=\"price\">from " + Pound + "600</span>", addOns);
            Assert.Contains("<span class=\"price\">" + Pound + "60 for each 20</span>", addOns);

            // The two prices that are neither a service nor an add-on, and how a price is paid.
            Assert.Contains("It costs " + Pound + "500, and that comes off the price if you go ahead.", main);
            Assert.Contains("Extra work is " + Pound + "60 an hour.", main);
            Assert.Contains("50/50 or 3 " + Times + " " + Pound + "250", main);
            Assert.Contains("you pay " + Pound + "1,750 for a website with booking, or " + Pound + "2,250 for an online shop.", main);
        }

        // Typed into the page, a price would go on saying the old sum after it was changed in
        // the admin panel. What is taken off the list there has to go off this page too.
        [Fact]
        public async Task WhatIsChangedInTheDatabaseChangesOnThePage()
        {
            // A host of its own: the change must not reach the other tests of this class.
            using var own = new SqliteWebApplicationFactory();
            HttpClient client = own.CreateClient();

            using (IServiceScope scope = own.Services.CreateScope())
            {
                ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                Service system = await database.Services.SingleAsync(x => x.Slug == ServiceSlugs.CustomSystem);
                system.DescriptionPrice = 600;

                Service support = await database.Services.SingleAsync(x => x.Slug == ServiceSlugs.Support);
                support.HourPrice = null;

                Service shop = await database.Services.SingleAsync(x => x.Slug == ServiceSlugs.OnlineShop);
                shop.Price = 3200;

                List<SupportLevel> levels = await database.SupportLevels.OrderBy(x => x.DisplayOrder).ToListAsync();
                levels[0].Price = 40;

                AddOn codes = await database.AddOns.SingleAsync(x => x.Name == "Discount codes");
                codes.IsVisible = false;

                await database.SaveChangesAsync();
            }

            var main = PageParts.Of(await client.GetStringAsync(Address), "main");

            Assert.Contains("It costs " + Pound + "600, and that comes off", main);
            Assert.Contains("<span class=\"price\">" + Pound + "40<small>a month</small></span>", main);
            Assert.Contains("or " + Pound + "2,450 for an online shop.", main);
            Assert.DoesNotContain("Discount codes", main);

            // A price that its row no longer holds takes its sentence with it.
            Assert.DoesNotContain("Extra work is", main);
        }

        // The words of a piece of a page as a reader gets them: no tags, one space between words.
        private static string TextOf(string html)
        {
            return Regex.Replace(Regex.Replace(html, "<[^>]+>", " "), "\\s+", " ").Trim();
        }
    }
}
