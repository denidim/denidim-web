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
    using DenidimWeb.Web.ViewModels.Sectors;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The page of one kind of business, over the data the site starts with. When a kind has a
    // page at all is the rule's own tests' (SectorsServiceTests); here it is seen once, from
    // the page.
    public sealed class SectorPageServiceTests : IDisposable
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // A garage starts with the website with booking, so that is the price its title, its
        // lede and its head name, not the website's.
        [Fact]
        public async Task AKindsPageNamesThePriceOfTheServiceItStartsWith()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            SectorPageViewModel page = await NewService(context).GetAsync(SectorSlugs.Garages);

            Assert.Equal("Garage Website Design with MOT and Service Booking from " + Pound + "2,500", page.MetaTitle);
            Assert.Contains("A garage website with booking starts from " + Pound + "2,500,", page.Lede);
            Assert.Equal(ServiceSlugs.WebsiteWithBooking, page.StartService.Slug);
            Assert.Equal("from " + Pound + "2,500", page.StartService.Price);
            Assert.Equal("Websites from " + Pound + "750", page.Call.Label);
        }

        [Fact]
        public async Task AKindsPageHasItsListItsExamplesAndItsServicesInTheirOwnOrder()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            SectorPageViewModel page = await NewService(context).GetAsync(SectorSlugs.Garages);

            Assert.Equal("garages", page.Slug);
            Assert.Equal("Garages", page.Name);
            Assert.Equal("Garage website design, with MOT and service booking.", page.Heading);
            Assert.Equal("What a garage's website has to do.", page.NeedsHeading);
            Assert.Equal(5, page.Needs.Count);
            Assert.Equal("Show a fixed price for each job", page.Needs[0].Title);
            Assert.Equal(new[] { "three-ramps-garage" }, page.Cards.Select(x => x.Slug));

            // The rows of the list of services, with the numbers they have there.
            Assert.Equal(
                new[] { ServiceSlugs.Website, ServiceSlugs.WebsiteWithBooking, ServiceSlugs.BusinessOnline, ServiceSlugs.LocalSeo },
                page.Services.Select(x => x.Slug));
            Assert.Equal(new[] { "01", "02", "05", "07" }, page.Services.Select(x => x.Number));
        }

        // The site in daily use comes first, as on every list of the examples.
        [Fact]
        public async Task TheTradesmensPageShowsBothItsExamplesTheLiveSiteFirst()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            SectorPageViewModel page = await NewService(context).GetAsync(SectorSlugs.Tradesmen);

            Assert.Equal(new[] { "plumbing-handyman-surrey", "brightpile-carpet-cleaning" }, page.Cards.Select(x => x.Slug));
            Assert.Equal("from " + Pound + "750", page.StartService.Price);
        }

        // A page left with "{price}" in it would show the mark to every visitor.
        [Fact]
        public async Task NoKindsPageIsLeftWithAMarkInIt()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            string[] slugs = await context.Sectors.Select(x => x.Slug).ToArrayAsync();

            Assert.Equal(8, slugs.Length);
            foreach (string slug in slugs)
            {
                SectorPageViewModel page = await NewService(context).GetAsync(slug);

                string texts = string.Join(
                    "\n",
                    new[] { page.MetaTitle, page.MetaDescription, page.Heading, page.Lede, page.NeedsHeading }
                        .Concat(page.Needs.SelectMany(x => new[] { x.Title, x.Text })));
                Assert.Empty(PriceMarks.In(texts));
            }
        }

        // The salons have one example. Taken off the site, it leaves the kind with nothing to
        // show, and the kind with no page. A hidden kind and a slug no kind has have none either.
        [Fact]
        public async Task AKindWithNoExampleShownAHiddenKindOrAnUnknownSlugHasNoPage()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                PortfolioProject salon = await context.PortfolioProjects.SingleAsync(x => x.Slug == "topcoat-and-tea");
                salon.IsVisible = false;
                Sector shops = await context.Sectors.SingleAsync(x => x.Slug == SectorSlugs.Shops);
                shops.IsVisible = false;
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();

            Assert.Null(await NewService(fresh).GetAsync(SectorSlugs.Salons));
            Assert.Null(await NewService(fresh).GetAsync(SectorSlugs.Shops));
            Assert.Null(await NewService(fresh).GetAsync("no-such-kind"));
            Assert.NotNull(await NewService(fresh).GetAsync(SectorSlugs.Garages));
        }

        private static SectorPageService NewService(ApplicationDbContext context)
        {
            var sectors = new EfDeletableEntityRepository<Sector>(context);

            return new SectorPageService(
                new PortfolioService(new EfDeletableEntityRepository<PortfolioProject>(context), sectors),
                new ServicesService(new EfDeletableEntityRepository<Service>(context)),
                sectors);
        }

        // One start of the site, as far as the kinds need: the services, the add-ons, the kinds,
        // then the examples, each saved before the next as ApplicationDbContextSeeder does.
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
