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

    public sealed class TermsPageServiceTests : IDisposable
    {
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task TheModelCarriesItsMetaDataEveryServicePriceAndTheCall()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            var service = new TermsPageService(new ServicesService(new EfDeletableEntityRepository<Service>(context)));

            TermsPageViewModel model = await service.GetAsync();

            Assert.Equal("Terms", model.MetaTitle);
            Assert.InRange(model.MetaDescription.Length, 100, 170);
            Assert.Equal(Pound + "750", model.Prices.Website);
            Assert.Equal(Pound + "250", model.Prices.WebsiteInThree);
            Assert.Equal(Pound + "2,500", model.Prices.WebsiteWithBooking);
            Assert.Equal(Pound + "3,000", model.Prices.OnlineShop);
            Assert.Equal(Pound + "5,000", model.Prices.CustomSystem);
            Assert.Equal(Pound + "350", model.Prices.BusinessOnline);
            Assert.Equal(Pound + "1,750", model.Prices.MoveUpToBooking);
            Assert.Equal(Pound + "35", model.Prices.Support);
            Assert.Equal(Pound + "240", model.Prices.LocalSeo);
            Assert.Equal(Pound + "180", model.Prices.SocialMedia);
            Assert.Equal(Pound + "500", model.Prices.Description);
            Assert.Equal(Pound + "60", model.Prices.Hour);
            Assert.Equal("Terms", model.Call.Label);
        }

        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            await new ServicesSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
        }
    }
}
