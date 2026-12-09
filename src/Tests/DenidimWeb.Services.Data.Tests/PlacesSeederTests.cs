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

    // The places the site builds pages for and the texts of their pages (PlacesSeeder, PlacePages).
    public sealed class PlacesSeederTests : IDisposable
    {
        // The pound sign by its number, for the reason ServicesSeederTests gives.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task AFreshDatabaseGetsSurreyWithItsTextsAndStartingService()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            Place surrey = await context.Places
                .Include(x => x.StartService)
                .SingleAsync(x => x.Slug == PlaceSlugs.Surrey);

            Assert.True(surrey.IsVisible);
            Assert.Equal("Surrey", surrey.Name);
            Assert.Equal(ServiceSlugs.Website, surrey.StartService.Slug);
            Assert.StartsWith("Custom websites, online booking systems", surrey.Lede);
            Assert.Equal("Built for Surrey businesses, proven here.", surrey.LocalHeading);
            Assert.Equal(4, surrey.LocalPoints.Split('\n').Length);
        }

        // Sqlite keeps a text of any length and PostgreSQL does not: a column overflow stops the
        // live site from starting while every other test passes.
        [Fact]
        public async Task EverySeededPlaceFitsItsColumnsAndTheRuleForAnAddress()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            foreach (Place place in await context.Places.ToListAsync())
            {
                var problems = new List<ValidationResult>();
                bool fits = Validator.TryValidateObject(place, new ValidationContext(place), problems, validateAllProperties: true);

                Assert.True(fits, place.Slug + ": " + string.Join("; ", problems.Select(x => x.ErrorMessage)));
            }
        }

        [Fact]
        public async Task EverySeededTitleAndDescriptionNamesThePriceByItsMarkAndNotAsANumber()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            foreach (Place place in await context.Places.ToListAsync())
            {
                Assert.Contains(PriceMarks.Price, place.MetaTitle);
                Assert.Contains(PriceMarks.Price, place.MetaDescription);
                Assert.DoesNotContain(Pound, place.MetaTitle);
                Assert.DoesNotContain(Pound, place.MetaDescription);
            }
        }

        [Fact]
        public void ASeededTextCarriesOnlyThePriceMark()
        {
            foreach (PlacePages.PlacePage page in PlacePages.All())
            {
                foreach (string text in new[] { page.Lede, page.LocalHeading }.Concat(page.LocalPoints))
                {
                    Assert.All(PriceMarks.In(text), mark => Assert.Equal(PriceMarks.Price, mark));
                }
            }
        }

        // The seeding runs on every start of the site: changes made in the admin panel must stay.
        [Fact]
        public async Task APlaceChangedLaterIsNotWrittenOverByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Place surrey = await context.Places.SingleAsync(x => x.Slug == PlaceSlugs.Surrey);
                surrey.Lede = "An updated lede.";
                surrey.LocalPoints = null;
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();
            Place kept = await after.Places.SingleAsync(x => x.Slug == PlaceSlugs.Surrey);

            Assert.Equal("An updated lede.", kept.Lede);
            Assert.Null(kept.LocalPoints);
            Assert.Equal(1, await after.Places.CountAsync());
        }

        [Fact]
        public async Task ADeletedPlaceIsNotBroughtBackByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Place surrey = await context.Places.SingleAsync(x => x.Slug == PlaceSlugs.Surrey);
                surrey.IsDeleted = true;
                surrey.DeletedOn = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();

            Assert.Equal(0, await after.Places.CountAsync());
            Assert.Equal(1, await after.Places.IgnoreQueryFilters().CountAsync());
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
