namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Pricing;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Pricing;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The model of the list of prices, over the services, the levels of support and the
    // add-ons as the site starts with them.
    public sealed class PricingPageServiceTests : IDisposable
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // "Every price in one list" is what the page's title promises, so the model has to
        // carry every kind of price there is.
        [Fact]
        public async Task TheModelHasEveryPriceOfTheList()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            PricingPageViewModel model = await NewService(context).GetAsync();

            Assert.Equal(5, model.Services.Built.Count);
            Assert.Equal(3, model.Services.Monthly.Count);
            Assert.Equal(new[] { Pound + "35", Pound + "80", "from " + Pound + "150" }, model.SupportLevels.Select(x => x.Price));
            Assert.Equal(10, model.AddOns.Count);
            Assert.Equal(Pound + "500", model.Prices.Description);
            Assert.Equal(Pound + "60", model.Prices.Hour);
            Assert.Equal("Website Prices: Every Service and Add-on in One List", model.MetaTitle);
            Assert.Equal("Websites from " + Pound + "750", model.Call.Label);
        }

        // The description is what a search result shows under the title. It names four of the
        // prices, so it follows them, and it has to fit: a search result shows about 155
        // characters and cuts the rest.
        [Fact]
        public async Task TheDescriptionNamesThePricesOfTodayAndFitsASearchResult()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service website = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                website.Price = 850;
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();

            PricingPageViewModel model = await NewService(fresh).GetAsync();

            Assert.Equal(
                "Every price in one list: websites from " + Pound + "850, websites with booking from " + Pound + "2,500, online shops from " + Pound + "3,000, support from " + Pound + "35 a month, and each add-on.",
                model.MetaDescription);
            Assert.InRange(model.MetaDescription.Length, 100, 160);
        }

        private static PricingPageService NewService(ApplicationDbContext context)
        {
            var priceList = new PriceListService(
                new EfDeletableEntityRepository<SupportLevel>(context),
                new EfDeletableEntityRepository<AddOn>(context));

            return new PricingPageService(new ServicesService(new EfDeletableEntityRepository<Service>(context)), priceList);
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
