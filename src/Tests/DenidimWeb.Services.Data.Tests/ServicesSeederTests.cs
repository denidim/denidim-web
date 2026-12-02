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

    public sealed class ServicesSeederTests : IDisposable
    {
        // The pound sign by its number. Typed as the sign, it would be damaged by a wrong file
        // encoding in the same way as the seeder's own text, and the two would still match.
        private const char Pound = (char)163;

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The slugs are the pages' addresses. An address is kept for good once it is public, so
        // one changed in the seeder by mistake fails here.
        [Fact]
        public async Task AFreshDatabaseGetsTheEightServicesInTheOrderTheyAreSoldIn()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            List<Service> services = await context.Services.OrderBy(x => x.DisplayOrder).ToListAsync();

            Assert.Equal(
                new[]
                {
                    "small-business-website",
                    "website-with-booking-and-quotes",
                    "online-shop",
                    "bespoke-booking-system",
                    "google-business-profile-setup",
                    "website-support",
                    "local-seo",
                    "social-media-management",
                },
                services.Select(x => x.Slug));
            Assert.Equal(new[] { 750m, 2500m, 3000m, 5000m, 350m, 35m, 240m, 180m }, services.Select(x => x.Price));
            Assert.Equal(5, services.Count(x => x.Group == ServiceGroup.Built));
            Assert.All(services, x => Assert.True(x.IsVisible));
            Assert.Equal("Small Business Website {price}, Pay Once and Own It", services[0].MetaTitle);
        }

        // A title is the first thing a search result shows. With the number typed into it, it
        // would go on saying the old price after the price was changed in the admin panel.
        [Fact]
        public void EverySeededTitleAndDescriptionNamesThePriceByItsMarkAndNotAsANumber()
        {
            foreach (Service service in ServicesSeeder.All())
            {
                Assert.Contains(PriceMarks.Price, service.MetaTitle);
                Assert.Contains(PriceMarks.Price, service.MetaDescription);
                Assert.DoesNotContain(Pound, service.MetaTitle);
                Assert.DoesNotContain(Pound, service.MetaDescription);
            }
        }

        // The tests run on Sqlite, which keeps a text of any length. PostgreSQL refuses one
        // longer than its column, and the services are added when the site starts: a text too
        // long would stop the live site from starting while every other test passed.
        [Fact]
        public void EverySeededServiceFitsItsColumnsAndTheRuleForAnAddress()
        {
            foreach (Service service in ServicesSeeder.All())
            {
                var problems = new List<ValidationResult>();
                bool fits = Validator.TryValidateObject(service, new ValidationContext(service), problems, validateAllProperties: true);

                Assert.True(fits, service.Slug + ": " + string.Join("; ", problems.Select(x => x.ErrorMessage)));
            }
        }

        // The seeder runs on every start of the site. Without this a deploy would put back the
        // first price and title over what was changed in the admin panel.
        [Fact]
        public async Task AServiceChangedLaterIsNotWrittenOverByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service website = await context.Services.SingleAsync(x => x.Slug == ServicesSeeder.Website);
                website.Price = 850;
                website.MetaTitle = "A new title";
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();
            Service kept = await after.Services.SingleAsync(x => x.Slug == ServicesSeeder.Website);

            Assert.Equal(850m, kept.Price);
            Assert.Equal("A new title", kept.MetaTitle);
            Assert.Equal(8, await after.Services.CountAsync());
        }

        // A deleted service stays in the table with a mark, and its slug stays taken. A seeder
        // that did not count it would try to add it again and stop the site from starting.
        [Fact]
        public async Task ADeletedServiceIsNotBroughtBackByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service social = await context.Services.SingleAsync(x => x.Slug == "social-media-management");
                social.IsDeleted = true;
                social.DeletedOn = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();

            Assert.Equal(7, await after.Services.CountAsync());
            Assert.Equal(8, await after.Services.IgnoreQueryFilters().CountAsync());
        }

        // One start of the site: the seeder runs, then what it added is saved.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            await new ServicesSeeder().SeedAsync(context, null);
            await context.SaveChangesAsync();
        }
    }
}
