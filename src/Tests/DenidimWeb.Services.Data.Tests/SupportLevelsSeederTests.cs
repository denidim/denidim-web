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

    public sealed class SupportLevelsSeederTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // A service's page says what a month of support costs once the months in the price are
        // over. A service tied to the wrong level would name the wrong price there.
        [Fact]
        public async Task AFreshDatabaseGetsTheThreeLevelsEachWithItsServices()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            List<SupportLevel> levels = await context.SupportLevels
                .Include(x => x.Services)
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();

            Assert.Equal(new[] { 35m, 80m, 150m }, levels.Select(x => x.Price));
            Assert.Equal(new[] { false, false, true }, levels.Select(x => x.IsPriceFrom));

            Assert.Equal(new[] { ServiceSlugs.Website }, levels[0].Services.Select(x => x.Slug));
            Assert.Equal(
                new[] { ServiceSlugs.OnlineShop, ServiceSlugs.WebsiteWithBooking },
                levels[1].Services.Select(x => x.Slug).OrderBy(x => x, StringComparer.Ordinal));
            Assert.Equal(new[] { ServiceSlugs.CustomSystem }, levels[2].Services.Select(x => x.Slug));
        }

        // The support is also a service of its own, with a price of its own: "from" the first
        // level. The list of services and a service's page must not name two different prices.
        [Fact]
        public async Task TheSupportServiceStartsAtThePriceOfTheFirstLevel()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            Service support = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Support);
            List<SupportLevel> levels = await context.SupportLevels.ToListAsync();

            Assert.True(support.IsPriceFrom);
            Assert.Equal(levels.Min(x => x.Price), support.Price);
        }

        // Sqlite keeps a text of any length and PostgreSQL does not: a name too long would stop
        // the live site from starting while the other tests passed.
        [Fact]
        public async Task EverySeededLevelFitsItsColumns()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            foreach (SupportLevel level in await context.SupportLevels.ToListAsync())
            {
                var problems = new List<ValidationResult>();
                bool fits = Validator.TryValidateObject(level, new ValidationContext(level), problems, validateAllProperties: true);

                Assert.True(fits, level.Name + ": " + string.Join("; ", problems.Select(x => x.ErrorMessage)));
            }
        }

        // The seeder runs on every start of the site. A level renamed in the admin panel must
        // not come back under its first name beside the renamed one.
        [Fact]
        public async Task ARenamedLevelIsNotAddedAgainByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                SupportLevel small = await context.SupportLevels.SingleAsync(x => x.Name == "A small website");
                small.Name = "A website of up to 6 pages";
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();

            Assert.Equal(3, await after.SupportLevels.CountAsync());
            Assert.False(await after.SupportLevels.AnyAsync(x => x.Name == "A small website"));
        }

        // One start of the site: the services first, saved, then the levels that point at them.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();

            await new ServicesSeeder().SeedAsync(context, null);
            await context.SaveChangesAsync();

            await new SupportLevelsSeeder().SeedAsync(context, null);
            await context.SaveChangesAsync();
        }
    }
}
