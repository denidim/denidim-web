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

    public sealed class ServicePagesSeederTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The services are there before their pages' texts are: on a database that already has
        // the eight services, the texts still have to arrive.
        [Fact]
        public async Task AServiceWithNoPageYetGetsItsTextsAndItsPlaceOnTheLadder()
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

            foreach (ServicePagesSeeder.ServicePage page in ServicePagesSeeder.All())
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

        // The seeder runs on every start of the site. Without this a deploy would put the first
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

        // One start of the site: the services first, saved, then the texts of their pages.
        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();

            await new ServicesSeeder().SeedAsync(context, null);
            await context.SaveChangesAsync();

            await new ServicePagesSeeder().SeedAsync(context, null);
            await context.SaveChangesAsync();
        }
    }
}
