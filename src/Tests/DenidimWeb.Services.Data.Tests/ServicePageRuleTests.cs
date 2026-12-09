namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Services;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // When a service has a page: shown, not deleted, and with a lede. The answer the database
    // gives and the answer for a row already read must be the same: where they differ, one
    // place links to a page that another answers "not found".
    public sealed class ServicePageRuleTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task OnlyAShownServiceWithALedeHasAPageInTheDatabaseAndInMemoryAlike()
        {
            using (ApplicationDbContext context = this.database.NewContext())
            {
                await new ServicesSeeder().SeedAsync(context);
                await context.SaveChangesAsync();

                Service hidden = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.Website);
                hidden.IsVisible = false;

                Service deleted = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.OnlineShop);
                deleted.IsDeleted = true;
                deleted.DeletedOn = DateTime.UtcNow;

                Service noLede = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);
                noLede.Lede = null;

                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            List<Service> all = await fresh.Services.IgnoreQueryFilters().ToListAsync();
            List<string> inDatabase = await fresh.Services
                .IgnoreQueryFilters()
                .Where(ServicePageRule.HasPage)
                .OrderBy(x => x.Slug)
                .Select(x => x.Slug)
                .ToListAsync();

            Assert.Equal(all.Count - 3, inDatabase.Count);
            Assert.DoesNotContain(ServiceSlugs.Website, inDatabase);
            Assert.DoesNotContain(ServiceSlugs.OnlineShop, inDatabase);
            Assert.DoesNotContain(ServiceSlugs.WebsiteWithBooking, inDatabase);

            Assert.Equal(inDatabase, all.Where(ServicePageRule.Allows).Select(x => x.Slug).OrderBy(x => x));
            Assert.False(ServicePageRule.Allows(null));
        }
    }
}
