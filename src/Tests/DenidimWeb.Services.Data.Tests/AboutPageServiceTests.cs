namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Pages;
    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Pages;

    using Xunit;

    public sealed class AboutPageServiceTests : IDisposable
    {
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task TheModelCarriesItsMetaDataThePricesSurreyAndTheCall()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            var service = new AboutPageService(
                new ServicesService(new EfDeletableEntityRepository<Service>(context)),
                new PlacesService(new EfDeletableEntityRepository<Place>(context)));

            AboutPageViewModel model = await service.GetAsync();

            Assert.Equal("About", model.MetaTitle);
            Assert.InRange(model.MetaDescription.Length, 100, 170);
            Assert.Equal(Pound + "750", model.Prices.Website);
            Assert.Equal(PlaceSlugs.Surrey, model.SurreyPlace?.Slug);
            Assert.Equal("About Denidim Web", model.Call.Label);
        }

        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            await new ServicesSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
            await new PlacesSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
        }
    }
}
