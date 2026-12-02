namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The model of the list of all the services, over the services as the site starts with
    // them.
    public sealed class AllServicesPageServiceTests : IDisposable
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
        public async Task TheModelHasTheEightServicesAndThePricesThePageNames()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            AllServicesPageViewModel model = await NewService(context).GetAsync();

            Assert.Equal(new[] { "01", "02", "03", "04", "05" }, model.Services.Built.Select(x => x.Number));
            Assert.Equal(new[] { "06", "07", "08" }, model.Services.Monthly.Select(x => x.Number));
            Assert.Equal(Pound + "3,000", model.Prices.OnlineShop);
            Assert.Equal(Pound + "2,250", model.Prices.MoveUpToShop);
            Assert.Equal("Websites, Shops and Booking Systems for Small UK Firms", model.MetaTitle);
            Assert.Equal("Websites from " + Pound + "750", model.Call.Label);
        }

        // The description is what a search result shows under the title. It names the price of
        // a website, so it follows that price, and it has to fit: a search result shows about
        // 155 characters and cuts the rest.
        [Fact]
        public async Task TheDescriptionNamesThePriceTheWebsiteHasTodayAndFitsASearchResult()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service website = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                website.Price = 850;
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();

            AllServicesPageViewModel model = await NewService(fresh).GetAsync();

            Assert.StartsWith("Websites from " + Pound + "850, websites with booking", model.MetaDescription);
            Assert.InRange(model.MetaDescription.Length, 100, 160);
        }

        private static AllServicesPageService NewService(ApplicationDbContext context)
        {
            return new AllServicesPageService(new ServicesService(new EfDeletableEntityRepository<Service>(context)));
        }

        // One start of the site: the seeder runs, then what it added is saved.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            await new ServicesSeeder().SeedAsync(context, null);
            await context.SaveChangesAsync();
        }
    }
}
