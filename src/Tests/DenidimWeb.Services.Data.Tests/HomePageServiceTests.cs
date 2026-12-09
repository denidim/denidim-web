namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Business;
    using DenidimWeb.Services.Data.Home;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Home;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The home page's model over the services as the site starts with them.
    public sealed class HomePageServiceTests : IDisposable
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

            HomePageViewModel model = await NewService(context).GetAsync();

            Assert.Equal(new[] { "01", "02", "03", "04", "05" }, model.Services.Built.Select(x => x.Number));
            Assert.Equal(new[] { "06", "07", "08" }, model.Services.Monthly.Select(x => x.Number));
            Assert.Equal(Pound + "750", model.Prices.Website);
            Assert.Equal(Pound + "1,750", model.Prices.MoveUpToBooking);
            Assert.Equal(Pound + "35", model.Prices.Support);
            Assert.Equal("Websites from " + Pound + "750", model.Call.Label);
        }

        // The home page shows every example as the list of the examples does: the live site
        // first, then the dearest first.
        [Fact]
        public async Task TheModelHasEveryExampleInItsOrderAndHowManyThereAre()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            HomePageViewModel model = await NewService(context).GetAsync();

            Assert.Equal(
                new[]
                {
                    "plumbing-handyman-surrey",
                    "pitch-circle-wheels",
                    "deyana-art",
                    "three-ramps-garage",
                    "brightpile-carpet-cleaning",
                    "zorie-immersive-studio",
                    "topcoat-and-tea",
                },
                model.Cards.Select(x => x.Slug));
            Assert.Equal("7 sheets", model.Sheets);
        }

        // "1 sheets" would be the first thing a careful reader noticed.
        [Fact]
        public async Task OneCardIsOneSheet()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                await context.PortfolioProjects
                    .Where(x => x.Slug != "topcoat-and-tea")
                    .ForEachAsync(x => x.IsVisible = false);
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();

            HomePageViewModel model = await NewService(fresh).GetAsync();

            Assert.Equal("topcoat-and-tea", Assert.Single(model.Cards).Slug);
            Assert.Equal("1 sheet", model.Sheets);
        }

        // The title and the description are what a search result shows. Both name the price of
        // a website, and a search result that went on saying the old one would be the first
        // thing a visitor saw.
        [Fact]
        public async Task TheTitleAndTheDescriptionNameThePriceTheWebsiteHasToday()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service website = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                website.Price = 850;
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();

            HomePageViewModel model = await NewService(fresh).GetAsync();

            Assert.Equal("Web Design for UK Businesses, from " + Pound + "850", model.MetaTitle);
            Assert.StartsWith("Websites from " + Pound + "850, booking systems", model.MetaDescription);
        }

        // A search result shows about 155 characters of a description and cuts the rest.
        [Fact]
        public async Task TheDescriptionFitsWhatASearchResultShows()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            HomePageViewModel model = await NewService(context).GetAsync();

            Assert.InRange(model.MetaDescription.Length, 100, 160);
        }

        // The page writes the business and the site for a search engine.
        [Fact]
        public async Task TheModelCarriesTheBusinessAndTheSiteRecords()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            HomePageViewModel model = await NewService(context).GetAsync();

            Assert.Equal("Organization", model.BusinessRecord["@type"]);
            Assert.Equal("WebSite", model.SiteRecord["@type"]);
        }

        private static HomePageService NewService(ApplicationDbContext context)
        {
            return new HomePageService(
                new ServicesService(new EfDeletableEntityRepository<Service>(context)),
                new PortfolioService(
                    new EfDeletableEntityRepository<PortfolioProject>(context),
                    new EfDeletableEntityRepository<Sector>(context)),
                new BusinessRecord());
        }

        // One start of the site, as far as the home page needs: each seeder runs and what it
        // added is saved before the next, in the order the site runs them in.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();

            foreach (ISeeder seeder in new ISeeder[] { new ServicesSeeder(), new AddOnsSeeder(), new SectorsSeeder(), new PortfolioProjectsSeeder() })
            {
                await seeder.SeedAsync(context);
                await context.SaveChangesAsync();
            }
        }
    }
}
