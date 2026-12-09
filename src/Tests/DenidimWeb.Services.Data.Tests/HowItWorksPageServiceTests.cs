namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Pages;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Pages;

    using Xunit;

    public sealed class HowItWorksPageServiceTests : IDisposable
    {
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task TheModelCarriesItsMetaDataAndTheCall()
        {
            HowItWorksPageViewModel model = await this.GetAsync();

            Assert.Equal("How It Works", model.MetaTitle);
            Assert.InRange(model.MetaDescription.Length, 100, 200);
            Assert.Equal("How it goes", model.Call.Label);
        }

        // Every price the steps name comes from the services' rows: a price changed in the
        // admin panel changes the page with it.
        [Fact]
        public async Task EveryPriceTheStepsNameIsWorkedOutFromTheServices()
        {
            HowItWorksPageViewModel model = await this.GetAsync();

            Assert.Equal(Pound + "250", model.Prices.WebsiteInThree);
            Assert.Equal(Pound + "35", model.Prices.Support);
            Assert.Equal(Pound + "2,500", model.Prices.WebsiteWithBooking);
            Assert.Equal(Pound + "3,000", model.Prices.OnlineShop);
            Assert.Equal(Pound + "500", model.Prices.Description);
            Assert.Equal(Pound + "1,750", model.Prices.MoveUpToBooking);
            Assert.Equal(Pound + "350", model.Prices.BusinessOnline);
        }

        private async Task<HowItWorksPageViewModel> GetAsync()
        {
            using (ApplicationDbContext seeding = this.database.NewContext())
            {
                await new ServicesSeeder().SeedAsync(seeding);
                await seeding.SaveChangesAsync();
            }

            using ApplicationDbContext context = this.database.NewContext();
            var service = new HowItWorksPageService(
                new ServicesService(new EfDeletableEntityRepository<Service>(context)));

            return await service.GetAsync();
        }
    }
}
