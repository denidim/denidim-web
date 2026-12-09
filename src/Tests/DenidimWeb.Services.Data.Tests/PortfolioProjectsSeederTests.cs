namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Seeding;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The example sites and the texts of their pages, which arrive together
    // (PortfolioProjectsSeeder, PortfolioProjectPages).
    public sealed class PortfolioProjectsSeederTests : IDisposable
    {
        // The pound sign by its number, for the reason ServicesSeederTests gives.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The slugs are the pages' addresses, and the order is the order of the cards: the site
        // in daily use first, then the dearest first. Only that one is not an example.
        [Fact]
        public async Task AFreshDatabaseGetsTheSevenExamplesInTheOrderOfTheCards()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            List<PortfolioProject> projects = await context.PortfolioProjects.OrderBy(x => x.DisplayOrder).ToListAsync();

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
                projects.Select(x => x.Slug));
            Assert.All(projects, x => Assert.True(x.IsVisible));
            Assert.Equal(new[] { "plumbing-handyman-surrey" }, projects.Where(x => !x.IsExample).Select(x => x.Slug));
            Assert.Equal("https://three-ramps.denidimweb.co.uk", projects[3].Url);
            Assert.Equal("/img/work/three-ramps-garage-desktop.webp", projects[3].DesktopImagePath);
            Assert.Equal("/img/work/three-ramps-garage-phone.webp", projects[3].MobileImagePath);
        }

        // An example's page is drawn from these blocks. One added without its texts would show
        // a heading and nothing under it.
        [Fact]
        public async Task ANewExampleArrivesWithItsTexts()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            PortfolioProject garage = await context.PortfolioProjects.SingleAsync(x => x.Slug == "three-ramps-garage");

            Assert.StartsWith("A garage with three ramps in south-west London", garage.Lede);
            Assert.StartsWith("Find \"Which light is on?\"", garage.TryThis);
            Assert.Equal(6, garage.Does.Split('\n').Length);
            Assert.Equal(4, garage.WhenYours.Split('\n').Length);
            Assert.Equal("A site like this one starts {price}.", garage.PriceNote);
        }

        // The site in daily use is not an example: nobody is asked to try it, and it is
        // already somebody's. Its page leaves both blocks off.
        [Fact]
        public async Task TheSiteInDailyUseHasNothingToTryAndNothingToAdd()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            PortfolioProject live = await context.PortfolioProjects.SingleAsync(x => x.Slug == "plumbing-handyman-surrey");

            Assert.NotEmpty(live.Lede);
            Assert.Equal(7, live.Does.Split('\n').Length);
            Assert.Null(live.TryThis);
            Assert.Null(live.WhenYours);
        }

        // The live firm is in Surrey, so Surrey's page lists it. The six invented examples have
        // no place of their own.
        [Fact]
        public async Task TheLiveFirmBelongsToSurreyAndTheInventedExamplesBelongToNoPlace()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            List<PortfolioProject> projects = await context.PortfolioProjects
                .Include(x => x.Place)
                .ToListAsync();

            PortfolioProject live = projects.Single(x => x.Slug == "plumbing-handyman-surrey");
            Assert.Equal(PlaceSlugs.Surrey, live.Place?.Slug);

            Assert.All(projects.Where(x => x.IsExample), example => Assert.Null(example.PlaceId));
        }

        // The service an example shows sets what a site like it costs, and its kinds are the
        // pages it stands on. A pair set wrong puts a shop on the page for garages, or prices a
        // garage as a website with no booking.
        [Theory]
        [InlineData("plumbing-handyman-surrey", ServiceSlugs.CustomSystem, new[] { SectorSlugs.Plumbers, SectorSlugs.Tradesmen })]
        [InlineData("pitch-circle-wheels", ServiceSlugs.OnlineShop, new[] { SectorSlugs.Shops })]
        [InlineData("deyana-art", ServiceSlugs.OnlineShop, new[] { SectorSlugs.Artists, SectorSlugs.Shops })]
        [InlineData("three-ramps-garage", ServiceSlugs.WebsiteWithBooking, new[] { SectorSlugs.Garages })]
        [InlineData("brightpile-carpet-cleaning", ServiceSlugs.WebsiteWithBooking, new[] { SectorSlugs.CarpetCleaners, SectorSlugs.Tradesmen })]
        [InlineData("zorie-immersive-studio", ServiceSlugs.Website, new[] { SectorSlugs.Consultancies })]
        [InlineData("topcoat-and-tea", ServiceSlugs.Website, new[] { SectorSlugs.Salons })]
        public async Task AnExampleShowsItsServiceAndStandsUnderItsKinds(string slug, string service, string[] sectors)
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            PortfolioProject project = await context.PortfolioProjects
                .Include(x => x.Services)
                .Include(x => x.Sectors)
                .SingleAsync(x => x.Slug == slug);

            Assert.Equal(new[] { service }, project.Services.Select(x => x.Slug));
            Assert.Equal(sectors, project.Sectors.Select(x => x.Slug).OrderBy(x => x, StringComparer.Ordinal));
        }

        // Only Zorie shows an add-on: twelve pages, six more than a website holds. Without the
        // pair its price would be the website's alone.
        [Fact]
        public async Task OnlyZorieShowsAnAddOnAndShowsItSixTimes()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            List<PortfolioProjectAddOn> pairs = await context.PortfolioProjectAddOns
                .Include(x => x.Project)
                .Include(x => x.AddOn)
                .ToListAsync();

            PortfolioProjectAddOn pair = Assert.Single(pairs);
            Assert.Equal("zorie-immersive-studio", pair.Project.Slug);
            Assert.Equal(AddOnCodes.ExtraPage, pair.AddOn.Code);
            Assert.Equal(6, pair.Count);
        }

        // The tests run on Sqlite, which keeps a text of any length. PostgreSQL refuses one
        // longer than its column, and the examples are added when the site starts: a text too
        // long would stop the live site from starting while every other test passed.
        [Fact]
        public async Task EverySeededExampleFitsItsColumnsAndTheRuleForAnAddress()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            foreach (PortfolioProject project in await context.PortfolioProjects.ToListAsync())
            {
                var problems = new List<ValidationResult>();
                bool fits = Validator.TryValidateObject(project, new ValidationContext(project), problems, validateAllProperties: true);

                Assert.True(fits, project.Slug + ": " + string.Join("; ", problems.Select(x => x.ErrorMessage)));
            }
        }

        // The sentence about the price names the sum by its mark, so it follows the prices of
        // the service and the add-ons when they change. No other mark is filled on the page:
        // one would stay there as it is, for every visitor to see.
        [Fact]
        public void ASeededTextCarriesOnlyThePriceMarkAndThePriceLineCarriesIt()
        {
            foreach (PortfolioProjectPages.ProjectPage page in PortfolioProjectPages.All())
            {
                IEnumerable<string> texts = new[] { page.Lede, page.TryThis, page.PriceNote }
                    .Where(x => x != null)
                    .Concat(page.Does)
                    .Concat(page.WhenYours ?? Array.Empty<string>());

                foreach (string text in texts)
                {
                    Assert.All(PriceMarks.In(text), mark => Assert.Equal(PriceMarks.Price, mark));
                }

                Assert.Contains(PriceMarks.Price, page.PriceNote);
                Assert.DoesNotContain(Pound, page.PriceNote);
            }
        }

        // The seeding runs on every start of the site. Without this a deploy would put the first
        // texts back over what was changed in the admin panel, and an add-on taken off there
        // would come back.
        [Fact]
        public async Task AnExampleChangedLaterIsNotWrittenOverByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                PortfolioProject zorie = await context.PortfolioProjects
                    .Include(x => x.AddOns)
                    .SingleAsync(x => x.Slug == "zorie-immersive-studio");
                zorie.Summary = "A new line for the card.";
                zorie.TryThis = null;
                zorie.IsVisible = false;
                context.PortfolioProjectAddOns.RemoveRange(zorie.AddOns);
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();
            PortfolioProject kept = await after.PortfolioProjects
                .Include(x => x.AddOns)
                .SingleAsync(x => x.Slug == "zorie-immersive-studio");

            Assert.Equal("A new line for the card.", kept.Summary);
            Assert.Null(kept.TryThis);
            Assert.False(kept.IsVisible);
            Assert.Empty(kept.AddOns);
            Assert.Equal(7, await after.PortfolioProjects.CountAsync());
        }

        // A deleted example stays in the table with a mark, and its slug stays taken. A seeder
        // that did not count it would try to add it again and stop the site from starting.
        [Fact]
        public async Task ADeletedExampleIsNotBroughtBackByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                PortfolioProject salon = await context.PortfolioProjects.SingleAsync(x => x.Slug == "topcoat-and-tea");
                salon.IsDeleted = true;
                salon.DeletedOn = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();

            Assert.Equal(6, await after.PortfolioProjects.CountAsync());
            Assert.Equal(7, await after.PortfolioProjects.IgnoreQueryFilters().CountAsync());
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
