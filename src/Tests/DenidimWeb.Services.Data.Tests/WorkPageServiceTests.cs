namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Portfolio;

    using Xunit;

    // The model of the list of the example sites, over the data the site starts with.
    public sealed class WorkPageServiceTests : IDisposable
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The live site first, then the dearest first: the order the cards stand in.
        [Fact]
        public async Task TheModelHasEveryExampleInItsOrderAndEveryKindWithAPage()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            WorkPageViewModel model = await NewService(context).GetAsync();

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
            Assert.Equal(8, model.Sectors.Count);
            Assert.Contains(model.Sectors, x => x.Slug == SectorSlugs.Garages);
            Assert.Equal("Websites from " + Pound + "750", model.Call.Label);
        }

        // The first card is on the first screen. Left to load when it is reached, its picture
        // would be asked for late and last, and the page would count as slow.
        [Fact]
        public async Task OnlyTheFirstCardIsOnTheFirstScreen()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            WorkPageViewModel model = await NewService(context).GetAsync();

            Assert.True(model.Cards[0].OnFirstScreen);
            Assert.All(model.Cards.Skip(1), x => Assert.False(x.OnFirstScreen));
        }

        // A search result shows about 155 characters of a description and cuts the rest.
        [Fact]
        public async Task TheTitleAndTheDescriptionFitWhatASearchResultShows()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            WorkPageViewModel model = await NewService(context).GetAsync();

            Assert.Equal("Example Websites You Can Open and Try", model.MetaTitle);
            Assert.InRange(model.MetaDescription.Length, 100, 160);
        }

        private static WorkPageService NewService(ApplicationDbContext context)
        {
            return new WorkPageService(
                new PortfolioService(
                    new EfDeletableEntityRepository<PortfolioProject>(context),
                    new EfDeletableEntityRepository<Sector>(context)),
                new SectorsService(new EfDeletableEntityRepository<Sector>(context)),
                new ServicesService(new EfDeletableEntityRepository<Service>(context)));
        }

        // One start of the site, as far as the examples need: what they are tied to, then the
        // examples, each saved before the next as ApplicationDbContextSeeder does.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            await new ServicesSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
            await new AddOnsSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
            await new SectorsSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
            await new PortfolioProjectsSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
        }
    }
}
