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
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Portfolio;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The page of one example, over the data the site starts with.
    public sealed class ExamplePageServiceTests : IDisposable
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
        public async Task AnExamplesPageHasItsTextsAndWhatASiteLikeItCosts()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            ExamplePageViewModel page = await NewService(context).GetAsync("three-ramps-garage");

            Assert.Equal("Three Ramps Garage", page.Example.Name);
            Assert.Equal("Example · Website with booking and quotes", page.Tag);
            Assert.Equal("Three Ramps Garage: a fixed price and a booking for every job.", page.Heading);
            Assert.Equal("A site like this one starts from " + Pound + "2,500.", page.PriceNote);
            Assert.Equal(6, page.Does.Count);
            Assert.Equal("A fixed price for each job", page.Does[0].Title);
            Assert.Equal(4, page.WhenYours.Count);
            Assert.Equal("Websites from " + Pound + "750", page.Call.Label);

            PriceRowViewModel service = Assert.Single(page.Costs);
            Assert.Equal("Website with booking and quotes", service.Name);
            Assert.Equal(ServiceSlugs.WebsiteWithBooking, service.Slug);
            Assert.Equal("from " + Pound + "2,500", service.Price);
        }

        // A site like Zorie is a website and six extra pages. The rows are the parts of the sum
        // its card shows, so the two cannot disagree.
        [Fact]
        public async Task TheRowsOfThePriceAreTheServiceAndEachAddOnWithItsCount()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            ExamplePageViewModel page = await NewService(context).GetAsync("zorie-immersive-studio");

            Assert.Equal(new[] { "Website for a small firm", "An extra page × 6" }, page.Costs.Select(x => x.Name));
            Assert.Equal(new[] { "from " + Pound + "750", "from " + Pound + "540" }, page.Costs.Select(x => x.Price));
            Assert.Null(page.Costs[1].Slug);
            Assert.Equal("from " + Pound + "1,290", page.Example.Price);
            Assert.Equal("A site like this one, with its six extra pages, starts from " + Pound + "1,290.", page.PriceNote);
        }

        // The site in daily use is no example: nothing to try, no "when it is yours", and the
        // sentence of its price names the custom system's.
        [Fact]
        public async Task TheSiteInDailyUseHasOnlyTheBlocksItHasTextsFor()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            ExamplePageViewModel page = await NewService(context).GetAsync("plumbing-handyman-surrey");

            Assert.Equal("Live · in daily use · Custom system", page.Tag);
            Assert.Null(page.Example.TryThis);
            Assert.Empty(page.WhenYours);
            Assert.Equal(7, page.Does.Count);
            Assert.StartsWith("Custom systems start from " + Pound + "5,000.", page.PriceNote);
            Assert.Equal(PlaceSlugs.Surrey, page.Place?.Slug);
        }

        // A page left with "{price}" in it would show the mark to every visitor.
        [Fact]
        public async Task NoExamplesPageIsLeftWithAMarkInIt()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            string[] slugs = await context.PortfolioProjects.Select(x => x.Slug).ToArrayAsync();

            Assert.Equal(7, slugs.Length);
            foreach (string slug in slugs)
            {
                ExamplePageViewModel page = await NewService(context).GetAsync(slug);

                string texts = string.Join(
                    "\n",
                    new[] { page.MetaTitle, page.MetaDescription, page.Heading, page.Lede, page.PriceNote }
                        .Concat(page.Does.Concat(page.WhenYours).SelectMany(x => new[] { x.Title, x.Text })));
                Assert.Empty(PriceMarks.In(texts));
            }
        }

        // An example taken off the site has no page, and neither has a slug no example has.
        [Fact]
        public async Task AHiddenExampleOrAnUnknownSlugHasNoPage()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                PortfolioProject garage = await context.PortfolioProjects.SingleAsync(x => x.Slug == "three-ramps-garage");
                garage.IsVisible = false;
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();

            Assert.Null(await NewService(fresh).GetAsync("three-ramps-garage"));
            Assert.Null(await NewService(fresh).GetAsync("no-such-site"));
        }

        private static ExamplePageService NewService(ApplicationDbContext context)
        {
            var projects = new EfDeletableEntityRepository<PortfolioProject>(context);

            return new ExamplePageService(
                new PortfolioService(projects, new EfDeletableEntityRepository<Sector>(context)),
                new PlacesService(new EfDeletableEntityRepository<Place>(context)),
                new ServicesService(new EfDeletableEntityRepository<Service>(context)),
                projects);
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
            await new PlacesSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
            await new PortfolioProjectsSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
        }
    }
}
