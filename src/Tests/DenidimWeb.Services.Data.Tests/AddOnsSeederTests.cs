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

    public sealed class AddOnsSeederTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // An add-on with no service would be on no service's page, and a pair left out would
        // hide a price from the page it belongs on.
        [Fact]
        public async Task AFreshDatabaseGetsTheTenAddOnsEachWithItsServices()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            List<AddOn> addOns = await context.AddOns
                .Include(x => x.Services)
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();

            Assert.Equal(10, addOns.Count);
            Assert.All(addOns, x => Assert.NotEmpty(x.Services));
            Assert.All(addOns, x => Assert.True(x.IsVisible));

            Assert.Equal("An extra page", addOns[0].Name);
            Assert.Equal(
                new[] { ServicesSeeder.OnlineShop, ServicesSeeder.Website, ServicesSeeder.WebsiteWithBooking },
                addOns[0].Services.Select(x => x.Slug).OrderBy(x => x, StringComparer.Ordinal));

            AddOn discountCodes = addOns.Single(x => x.Name == "Discount codes");
            Assert.Equal(new[] { ServicesSeeder.OnlineShop }, discountCodes.Services.Select(x => x.Slug));
            Assert.Equal(300m, discountCodes.Price);
            Assert.True(discountCodes.IsPriceFrom);

            // The one add-on with a fixed price for a set amount.
            AddOn moreProducts = addOns.Single(x => x.Name == "Entering more products");
            Assert.Equal(60m, moreProducts.Price);
            Assert.False(moreProducts.IsPriceFrom);
            Assert.Equal("for each 20", moreProducts.PriceNote);
        }

        // Sqlite keeps a text of any length and PostgreSQL does not: a name too long would stop
        // the live site from starting while the other tests passed.
        [Fact]
        public async Task EverySeededAddOnFitsItsColumns()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            foreach (AddOn addOn in await context.AddOns.ToListAsync())
            {
                var problems = new List<ValidationResult>();
                bool fits = Validator.TryValidateObject(addOn, new ValidationContext(addOn), problems, validateAllProperties: true);

                Assert.True(fits, addOn.Name + ": " + string.Join("; ", problems.Select(x => x.ErrorMessage)));
            }
        }

        // The seeder runs on every start of the site. An add-on renamed in the admin panel must
        // not come back under its first name beside the renamed one.
        [Fact]
        public async Task ARenamedAddOnIsNotAddedAgainByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                AddOn extraPage = await context.AddOns.SingleAsync(x => x.Name == "An extra page");
                extraPage.Name = "One more page";
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();

            Assert.Equal(10, await after.AddOns.CountAsync());
            Assert.False(await after.AddOns.AnyAsync(x => x.Name == "An extra page"));
        }

        // One start of the site: the services first, saved, then the add-ons that point at them.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();

            await new ServicesSeeder().SeedAsync(context, null);
            await context.SaveChangesAsync();

            await new AddOnsSeeder().SeedAsync(context, null);
            await context.SaveChangesAsync();
        }
    }
}
