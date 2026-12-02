namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Pricing;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // What has a price and is not a service, over the levels of support and the add-ons as the
    // site starts with them.
    public sealed class PriceListServiceTests : IDisposable
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task TheLevelsOfSupportAreListedInTheirOrderEachWithWhatAMonthCosts()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            IReadOnlyList<SupportLevelViewModel> levels = await NewService(context).GetSupportLevelsAsync();

            Assert.Equal(new[] { "A small website", "A website with booking or a shop", "A custom system" }, levels.Select(x => x.Name));
            Assert.Equal(new[] { Pound + "35", Pound + "80", "from " + Pound + "150" }, levels.Select(x => x.Price));
            Assert.All(levels, x => Assert.Equal("a month", x.PricePeriod));
        }

        // The list of prices says what each add-on can be added to: a visitor who came for the
        // price of one thing has to see whether it is for the site they have in mind.
        [Fact]
        public async Task EveryAddOnIsListedWithItsPriceAndTheServicesItGoesWith()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            IReadOnlyList<AddOnViewModel> addOns = await NewService(context).GetAddOnsAsync();

            Assert.Equal(11, addOns.Count);

            Assert.Equal("An extra page", addOns[0].Name);
            Assert.Equal("from " + Pound + "90", addOns[0].Price);
            Assert.Equal("Website for a small firm, Website with booking and quotes, Online shop", addOns[0].GoesWith);

            // Put in the list between the calendars and the accounts, by its number.
            Assert.StartsWith("A reminder by email", addOns[4].Name);
            Assert.Equal("from " + Pound + "600", addOns[4].Price);
            Assert.Equal("Website with booking and quotes", addOns[4].GoesWith);

            Assert.Equal("Customer accounts with a password", addOns[5].Name);
            Assert.Equal("Website with booking and quotes, Online shop", addOns[5].GoesWith);

            Assert.Equal("Entering more products", addOns[9].Name);
            Assert.Equal(Pound + "60 for each 20", addOns[9].Price);
            Assert.Equal("Online shop", addOns[9].GoesWith);
        }

        // What is hidden is not sold. A hidden add-on is off the list, a hidden service is not
        // named as something to add to, and an add-on left with nothing to be added to goes
        // off the list with it.
        [Fact]
        public async Task AnAddOnOrAServiceThatIsHiddenIsLeftOffTheList()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                AddOn invoices = await context.AddOns.SingleAsync(x => x.Name == "Invoices as PDF, sent by email");
                invoices.IsVisible = false;

                Service shop = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.OnlineShop);
                shop.IsVisible = false;

                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();

            IReadOnlyList<AddOnViewModel> addOns = await NewService(fresh).GetAddOnsAsync();

            Assert.Equal(
                new[]
                {
                    "An extra page",
                    "Card payment at booking, for example a " + Pound + "50 deposit",
                    "A separate calendar for each member of staff, up to 5",
                    "A reminder by email for any service that comes round again, for example an MOT or a boiler service",
                    "Customer accounts with a password",
                    "A link to another program (accounting, stock, eBay)",
                },
                addOns.Select(x => x.Name));
            Assert.Equal("Website for a small firm, Website with booking and quotes", addOns[0].GoesWith);
            Assert.Equal("Website with booking and quotes", addOns[4].GoesWith);
        }

        private static PriceListService NewService(ApplicationDbContext context)
        {
            return new PriceListService(
                new EfDeletableEntityRepository<SupportLevel>(context),
                new EfDeletableEntityRepository<AddOn>(context));
        }

        // One start of the site: each seeder runs and what it added is saved, in the order the
        // site runs them in.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();

            foreach (ISeeder seeder in new ISeeder[] { new ServicesSeeder(), new AddOnsSeeder(), new SupportLevelsSeeder() })
            {
                await seeder.SeedAsync(context, null);
                await context.SaveChangesAsync();
            }
        }
    }
}
