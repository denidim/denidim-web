namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Places;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    public sealed class PlacePageServiceTests : IDisposable
    {
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task SurreyPageHasItsTextsResolvedPriceLocalProjectServicesAndSectors()
        {
            await this.SeedAsync();

            PlacePageViewModel page = await this.GetAsync(PlaceSlugs.Surrey);

            Assert.NotNull(page);
            Assert.Equal("Web Design in Surrey from " + Pound + "750, Pay Once and Own It", page.MetaTitle);
            Assert.Contains("from " + Pound + "750", page.MetaDescription);
            Assert.Equal("Web design in Surrey.", page.Heading);
            Assert.Equal(ServiceSlugs.Website, page.StartService.Slug);
            Assert.Equal(4, page.LocalPoints.Count);
            Assert.Single(page.Cards);
            Assert.Equal("plumbing-handyman-surrey", page.Cards[0].Slug);
            Assert.Empty(page.Reviews);
            Assert.Equal(5, page.Services.Count);
            Assert.Equal(8, page.Sectors.Count);
            Assert.Equal("Web design in Surrey", page.Call.Label);
            Assert.Empty(PriceMarks.In(page.MetaTitle + page.MetaDescription + page.Lede));
        }

        [Fact]
        public async Task UnknownHiddenOrUnprovenPlaceReturnsNull()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Place surrey = await context.Places.SingleAsync(x => x.Slug == PlaceSlugs.Surrey);
                surrey.IsVisible = false;
                await context.SaveChangesAsync();
            }

            Assert.Null(await this.GetAsync(PlaceSlugs.Surrey));
            Assert.Null(await this.GetAsync("no-such-town"));
        }

        private async Task<PlacePageViewModel> GetAsync(string slug)
        {
            using ApplicationDbContext context = this.database.NewContext();

            var places = new EfDeletableEntityRepository<Place>(context);
            var sectors = new EfDeletableEntityRepository<Sector>(context);
            var projects = new EfDeletableEntityRepository<PortfolioProject>(context);

            var service = new PlacePageService(
                new PortfolioService(projects, sectors),
                new ReviewsService(new EfRepository<Review>(context), new PlacesService(places)),
                new SectorsService(sectors),
                new ServicesService(new EfDeletableEntityRepository<Service>(context)),
                places);

            return await service.GetAsync(slug);
        }

        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            foreach (ISeeder seeder in new ISeeder[] { new ServicesSeeder(), new AddOnsSeeder(), new SectorsSeeder(), new PlacesSeeder(), new PortfolioProjectsSeeder() })
            {
                await seeder.SeedAsync(context);
                await context.SaveChangesAsync();
            }
        }
    }
}
