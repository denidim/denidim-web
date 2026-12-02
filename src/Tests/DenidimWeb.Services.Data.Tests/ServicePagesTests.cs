namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Seeding;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Diagnostics;

    using Xunit;

    // The texts of the services' pages, which arrive together with the services
    // (ServicesSeeder).
    public sealed class ServicePagesTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // A service with no lede has no page: one added without its texts would answer "not
        // found" at its address.
        [Fact]
        public async Task ANewServiceArrivesWithItsTextsAndItsPlaceOnTheLadder()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            Service booking = await context.Services
                .Include(x => x.StepBefore)
                .Include(x => x.StepAfter)
                .SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);

            Assert.StartsWith("Everything in a website, plus online booking", booking.Lede);
            Assert.Equal(4, booking.Facts.Split('\n').Length);
            Assert.Equal(3, booking.ExampleSteps.Split('\n').Length);
            Assert.Equal(ServiceSlugs.Website, booking.StepBefore.Slug);
            Assert.Equal(ServiceSlugs.CustomSystem, booking.StepAfter.Slug);
        }

        // The ladder has ends and a branch, so a service's neighbours are written by hand, a
        // page at a time. One set wrong sends the ladder on that page to the wrong service.
        [Theory]
        [InlineData(ServiceSlugs.Website, null, ServiceSlugs.WebsiteWithBooking)]
        [InlineData(ServiceSlugs.OnlineShop, ServiceSlugs.Website, ServiceSlugs.CustomSystem)]
        [InlineData(ServiceSlugs.BusinessOnline, null, ServiceSlugs.Website)]
        [InlineData(ServiceSlugs.CustomSystem, ServiceSlugs.WebsiteWithBooking, null)]
        [InlineData(ServiceSlugs.Support, null, null)]
        [InlineData(ServiceSlugs.LocalSeo, null, null)]
        [InlineData(ServiceSlugs.SocialMedia, null, null)]
        public async Task APageStandsWhereItShouldOnTheLadder(string slug, string before, string after)
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();
            Service service = await context.Services
                .Include(x => x.StepBefore)
                .Include(x => x.StepAfter)
                .SingleAsync(x => x.Slug == slug);

            Assert.False(string.IsNullOrEmpty(service.Lede));
            Assert.Equal(before, service.StepBefore?.Slug);
            Assert.Equal(after, service.StepAfter?.Slug);
        }

        // The tests run on Sqlite, which keeps a text of any length. PostgreSQL refuses one
        // longer than its column, and the texts are added when the site starts: one too long
        // would stop the live site from starting while every other test passed.
        [Fact]
        public async Task EverySeededPageFitsItsColumns()
        {
            await this.SeedAsync();

            using ApplicationDbContext context = this.database.NewContext();

            foreach (Service service in await context.Services.ToListAsync())
            {
                var problems = new List<ValidationResult>();
                bool fits = Validator.TryValidateObject(service, new ValidationContext(service), problems, validateAllProperties: true);

                Assert.True(fits, service.Slug + ": " + string.Join("; ", problems.Select(x => x.ErrorMessage)));
            }
        }

        // A mark that is mistyped stays on the page as it is, for every visitor to see.
        [Fact]
        public void ASeededTextCarriesOnlyTheMarksThePageKnows()
        {
            var known = new[]
            {
                PriceMarks.Price, PriceMarks.Support, PriceMarks.Before, PriceMarks.MoveUp, PriceMarks.Description, PriceMarks.Hour,
            };

            foreach (ServicePages.ServicePage page in ServicePages.All())
            {
                // A block the page does not have is left out of the texts.
                IEnumerable<string> texts = new[] { page.Lede, page.NotIncluded, page.LadderNote }
                    .Concat(page.Facts)
                    .Concat(page.ExampleSteps ?? Array.Empty<string>())
                    .Concat(page.Examples ?? Array.Empty<string>())
                    .Concat(page.Process ?? Array.Empty<string>())
                    .Concat(page.Included);

                foreach (string text in texts)
                {
                    Assert.All(PriceMarks.In(text), mark => Assert.Contains(mark, known));
                }
            }
        }

        // The seeding runs on every start of the site. Without this a deploy would put the first
        // texts back over what was changed in the admin panel, and fill again a block that was
        // emptied there on purpose.
        [Fact]
        public async Task APageChangedLaterIsNotWrittenOverByTheNextStart()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service booking = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);
                booking.Lede = "A new lede.";
                booking.LadderNote = null;
                booking.StepAfterId = null;
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();
            Service kept = await after.Services.SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);

            Assert.Equal("A new lede.", kept.Lede);
            Assert.Null(kept.LadderNote);
            Assert.Null(kept.StepAfterId);
        }

        // The lede will be a field of the admin panel. Emptied there on purpose, it must stay
        // empty, and the next start must not take the empty lede for a page with no texts and
        // write the first ones over every other block.
        [Fact]
        public async Task AServiceWhoseLedeWasEmptiedKeepsItEmptyAndItsOtherBlocksAsTheyAre()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Service booking = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);
                booking.Lede = null;
                booking.Facts = "Price | {price} | A fact changed in the admin panel.";
                await context.SaveChangesAsync();
            }

            await this.SeedAsync();

            using ApplicationDbContext after = this.database.NewContext();
            Service kept = await after.Services.SingleAsync(x => x.Slug == ServiceSlugs.WebsiteWithBooking);

            Assert.Null(kept.Lede);
            Assert.Equal("Price | {price} | A fact changed in the admin panel.", kept.Facts);
        }

        // The services are saved first and their steps after. A start stopped between the two
        // saves must leave nothing behind: a service saved without its steps would never get
        // them, because the next start finds it there and leaves it alone.
        [Fact]
        public async Task AStartStoppedBetweenTheTwoSavesLeavesNoServiceBehind()
        {
            using (ApplicationDbContext context = this.database.NewContext(new SecondSaveFails()))
            {
                await Assert.ThrowsAsync<InvalidOperationException>(() => new ServicesSeeder().SeedAsync(context, null));
            }

            using ApplicationDbContext after = this.database.NewContext();

            Assert.Equal(0, await after.Services.IgnoreQueryFilters().CountAsync());
        }

        // One start of the site: the services, which bring the texts of their pages.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();

            await new ServicesSeeder().SeedAsync(context, null);
            await context.SaveChangesAsync();
        }

        // Stops the second save it sees, as a start of the site stopped halfway would be.
        private sealed class SecondSaveFails : SaveChangesInterceptor
        {
            private int saves;

            public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
            {
                this.Count();
                return base.SavingChanges(eventData, result);
            }

            public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
                DbContextEventData eventData,
                InterceptionResult<int> result,
                CancellationToken cancellationToken = default)
            {
                this.Count();
                return base.SavingChangesAsync(eventData, result, cancellationToken);
            }

            private void Count()
            {
                this.saves++;
                if (this.saves == 2)
                {
                    throw new InvalidOperationException("The start stopped between the two saves.");
                }
            }
        }
    }
}
