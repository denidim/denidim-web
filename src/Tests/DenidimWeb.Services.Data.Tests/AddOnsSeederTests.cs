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
        public async Task AFreshDatabaseGetsTheElevenAddOnsEachWithItsServices()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            List<AddOn> addOns = await context.AddOns
                .Include(x => x.Services)
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();

            Assert.Equal(11, addOns.Count);
            Assert.All(addOns, x => Assert.NotEmpty(x.Services));
            Assert.All(addOns, x => Assert.True(x.IsVisible));

            Assert.Equal("An extra page", addOns[0].Name);
            Assert.Equal(
                new[] { ServiceSlugs.OnlineShop, ServiceSlugs.Website, ServiceSlugs.WebsiteWithBooking },
                addOns[0].Services.Select(x => x.Slug).OrderBy(x => x, StringComparer.Ordinal));

            AddOn discountCodes = addOns.Single(x => x.Code == AddOnCodes.DiscountCodes);
            Assert.Equal(new[] { ServiceSlugs.OnlineShop }, discountCodes.Services.Select(x => x.Slug));
            Assert.Equal(300m, discountCodes.Price);
            Assert.True(discountCodes.IsPriceFrom);

            // The one add-on with a fixed price for a set amount.
            AddOn moreProducts = addOns.Single(x => x.Code == AddOnCodes.MoreProducts);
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

        // An add-on with no code could never be told from a missing one, and two with one code
        // would stop the site from starting on the unique index.
        [Fact]
        public void EveryAddOnOfTheListHasACodeOfItsOwn()
        {
            List<string> codes = AddOnsSeeder.All(ServicesBySlug()).Select(x => x.Code).ToList();

            Assert.All(codes, x => Assert.False(string.IsNullOrEmpty(x)));
            Assert.Equal(codes.Count, codes.Distinct(StringComparer.Ordinal).Count());
        }

        // A database seeded before an add-on was put in the list, as the developer's own one
        // was: the new add-on has to arrive, and the ones there must not arrive twice.
        [Fact]
        public async Task ADatabaseThatLacksOneAddOnGetsThatOneAndNothingElse()
        {
            await this.SeedAsync();

            // The row goes with its ties to the services, as if it had never been added.
            using (ApplicationDbContext context = this.database.NewContext())
            {
                AddOn invoicesBefore = await context.AddOns
                    .Include(x => x.Services)
                    .SingleAsync(x => x.Code == AddOnCodes.Invoices);
                invoicesBefore.Services.Clear();
                context.AddOns.Remove(invoicesBefore);
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();
            AddOn invoices = await after.AddOns
                .Include(x => x.Services)
                .SingleAsync(x => x.Code == AddOnCodes.Invoices);

            Assert.Equal(11, await after.AddOns.CountAsync());
            Assert.Equal(30, invoices.DisplayOrder);
            Assert.Equal(new[] { ServiceSlugs.WebsiteWithBooking }, invoices.Services.Select(x => x.Slug));
        }

        // The seeder runs on every start of the site. An add-on renamed in the admin panel must
        // not come back under its first name beside the renamed one.
        [Fact]
        public async Task ARenamedAddOnIsNotAddedAgainByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                AddOn extraPage = await context.AddOns.SingleAsync(x => x.Code == AddOnCodes.ExtraPage);
                extraPage.Name = "One more page";
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();

            Assert.Equal(11, await after.AddOns.CountAsync());
            Assert.False(await after.AddOns.AnyAsync(x => x.Name == "An extra page"));
        }

        // An add-on taken off sale in the admin panel stays in the table with a mark. The next
        // start must not put it back on sale.
        [Fact]
        public async Task ADeletedAddOnIsNotBroughtBackByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                AddOn codes = await context.AddOns.SingleAsync(x => x.Code == AddOnCodes.DiscountCodes);
                codes.IsDeleted = true;
                codes.DeletedOn = DateTime.UtcNow;
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();

            Assert.Equal(10, await after.AddOns.CountAsync());
            Assert.Equal(11, await after.AddOns.IgnoreQueryFilters().CountAsync());
        }

        // The seeder runs on every start of the site, so a start that finds the list complete
        // must add nothing.
        [Fact]
        public async Task ASecondStartAddsNothing()
        {
            await this.SeedAsync();
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            Assert.Equal(11, await context.AddOns.IgnoreQueryFilters().CountAsync());
        }

        // The services of the list, by their slugs, as the seeder reads them from the database.
        private static Dictionary<string, Service> ServicesBySlug()
        {
            return ServicesSeeder.All().ToDictionary(x => x.Slug);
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
