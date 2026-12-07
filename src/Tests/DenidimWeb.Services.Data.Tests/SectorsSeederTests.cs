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

    // The kinds of business and the texts of their pages, which arrive together
    // (SectorsSeeder, SectorPages).
    public sealed class SectorsSeederTests : IDisposable
    {
        // The pound sign by its number, for the reason ServicesSeederTests gives.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The slugs are the pages' addresses and the order is the footer's. An address is kept
        // for good once it is public, so one changed in the seeder by mistake fails here.
        [Fact]
        public async Task AFreshDatabaseGetsTheEightKindsInTheirOrder()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            List<Sector> sectors = await context.Sectors.OrderBy(x => x.DisplayOrder).ToListAsync();

            Assert.Equal(
                new[] { "tradesmen", "plumbers", "garages", "carpet-cleaners", "salons", "shops", "artists", "consultancies" },
                sectors.Select(x => x.Slug));
            Assert.All(sectors, x => Assert.True(x.IsVisible));
            Assert.Equal("Garages", sectors[2].Name);
        }

        // A kind with no lede has no page: one added without its texts would answer "not
        // found" at its address. The list arrives as one text, a point to a line.
        [Fact]
        public async Task ANewKindArrivesWithItsTexts()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            Sector garages = await context.Sectors.SingleAsync(x => x.Slug == SectorSlugs.Garages);

            Assert.StartsWith("Your customers want two things from your site", garages.Lede);
            Assert.Equal("What a garage's website has to do.", garages.NeedsHeading);
            Assert.Equal(5, garages.Needs.Split('\n').Length);
            Assert.StartsWith("Show a fixed price for each job | ", garages.Needs);
        }

        // The price a kind's page names is the price of the service it starts with, and its
        // list of services is the one each service's page links back from. A pair set wrong
        // shows a garage the price of a website it cannot book with.
        [Theory]
        [InlineData(SectorSlugs.Tradesmen, ServiceSlugs.Website, new[] { ServiceSlugs.Website, ServiceSlugs.WebsiteWithBooking, ServiceSlugs.CustomSystem, ServiceSlugs.BusinessOnline, ServiceSlugs.LocalSeo })]
        [InlineData(SectorSlugs.Plumbers, ServiceSlugs.Website, new[] { ServiceSlugs.Website, ServiceSlugs.WebsiteWithBooking, ServiceSlugs.CustomSystem, ServiceSlugs.BusinessOnline, ServiceSlugs.LocalSeo })]
        [InlineData(SectorSlugs.Garages, ServiceSlugs.WebsiteWithBooking, new[] { ServiceSlugs.Website, ServiceSlugs.WebsiteWithBooking, ServiceSlugs.BusinessOnline, ServiceSlugs.LocalSeo })]
        [InlineData(SectorSlugs.CarpetCleaners, ServiceSlugs.Website, new[] { ServiceSlugs.Website, ServiceSlugs.WebsiteWithBooking, ServiceSlugs.BusinessOnline, ServiceSlugs.LocalSeo })]
        [InlineData(SectorSlugs.Salons, ServiceSlugs.Website, new[] { ServiceSlugs.Website, ServiceSlugs.WebsiteWithBooking, ServiceSlugs.BusinessOnline, ServiceSlugs.SocialMedia })]
        [InlineData(SectorSlugs.Shops, ServiceSlugs.OnlineShop, new[] { ServiceSlugs.OnlineShop, ServiceSlugs.Support, ServiceSlugs.SocialMedia })]
        [InlineData(SectorSlugs.Artists, ServiceSlugs.Website, new[] { ServiceSlugs.Website, ServiceSlugs.OnlineShop, ServiceSlugs.SocialMedia })]
        [InlineData(SectorSlugs.Consultancies, ServiceSlugs.Website, new[] { ServiceSlugs.Website, ServiceSlugs.Support })]
        public async Task AKindStartsWithItsServiceAndIsSuitedByItsServices(string slug, string start, string[] services)
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            Sector sector = await context.Sectors
                .Include(x => x.StartService)
                .Include(x => x.Services)
                .SingleAsync(x => x.Slug == slug);

            Assert.Equal(start, sector.StartService.Slug);
            Assert.Equal(services.OrderBy(x => x, StringComparer.Ordinal), sector.Services.Select(x => x.Slug).OrderBy(x => x, StringComparer.Ordinal));
        }

        // The tests run on Sqlite, which keeps a text of any length. PostgreSQL refuses one
        // longer than its column, and the kinds are added when the site starts: a text too long
        // would stop the live site from starting while every other test passed.
        [Fact]
        public async Task EverySeededKindFitsItsColumnsAndTheRuleForAnAddress()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            foreach (Sector sector in await context.Sectors.ToListAsync())
            {
                var problems = new List<ValidationResult>();
                bool fits = Validator.TryValidateObject(sector, new ValidationContext(sector), problems, validateAllProperties: true);

                Assert.True(fits, sector.Slug + ": " + string.Join("; ", problems.Select(x => x.ErrorMessage)));
            }
        }

        // A title is the first thing a search result shows. With the number typed into it, it
        // would go on saying the old price after the price was changed in the admin panel.
        [Fact]
        public async Task EverySeededTitleAndDescriptionNamesThePriceByItsMarkAndNotAsANumber()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            foreach (Sector sector in await context.Sectors.ToListAsync())
            {
                Assert.Contains(PriceMarks.Price, sector.MetaTitle);
                Assert.Contains(PriceMarks.Price, sector.MetaDescription);
                Assert.DoesNotContain(Pound, sector.MetaTitle);
                Assert.DoesNotContain(Pound, sector.MetaDescription);
            }
        }

        // The page of a kind fills one mark, the price it starts with. Any other mark, or one
        // mistyped, would stay on the page as it is, for every visitor to see.
        [Fact]
        public void ASeededTextCarriesOnlyThePriceMark()
        {
            foreach (SectorPages.SectorPage page in SectorPages.All())
            {
                foreach (string text in new[] { page.Lede, page.NeedsHeading }.Concat(page.Needs))
                {
                    Assert.All(PriceMarks.In(text), mark => Assert.Equal(PriceMarks.Price, mark));
                }
            }
        }

        // The seeding runs on every start of the site. Without this a deploy would put the first
        // texts back over what was changed in the admin panel, and a service taken off a kind
        // there would come back.
        [Fact]
        public async Task AKindChangedLaterIsNotWrittenOverByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Sector shops = await context.Sectors.Include(x => x.Services).SingleAsync(x => x.Slug == SectorSlugs.Shops);
                shops.Name = "Independent shops";
                shops.Lede = "A new lede.";
                shops.Needs = null;
                shops.StartServiceId = null;
                shops.Services.Remove(shops.Services.Single(x => x.Slug == ServiceSlugs.SocialMedia));
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();
            Sector kept = await after.Sectors.Include(x => x.Services).SingleAsync(x => x.Slug == SectorSlugs.Shops);

            Assert.Equal("Independent shops", kept.Name);
            Assert.Equal("A new lede.", kept.Lede);
            Assert.Null(kept.Needs);
            Assert.Null(kept.StartServiceId);
            Assert.Equal(2, kept.Services.Count);
            Assert.Equal(8, await after.Sectors.CountAsync());
        }

        // A deleted kind stays in the table with a mark, and its slug stays taken. A seeder that
        // did not count it would try to add it again and stop the site from starting.
        [Fact]
        public async Task ADeletedKindIsNotBroughtBackByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Sector artists = await context.Sectors.SingleAsync(x => x.Slug == SectorSlugs.Artists);
                artists.IsDeleted = true;
                artists.DeletedOn = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();

            Assert.Equal(7, await after.Sectors.CountAsync());
            Assert.Equal(8, await after.Sectors.IgnoreQueryFilters().CountAsync());
        }

        // One start of the site, as far as the kinds need: the services they are tied to, then
        // the kinds, each saved before the next as ApplicationDbContextSeeder does.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            await new ServicesSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
            await new SectorsSeeder().SeedAsync(context);
            await context.SaveChangesAsync();
        }
    }
}
