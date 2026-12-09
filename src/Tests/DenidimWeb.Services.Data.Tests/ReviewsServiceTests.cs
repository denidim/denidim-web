namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Web.ViewModels.Reviews;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    public sealed class ReviewsServiceTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task HasAnyIsFalseWhenEmptyOrOnlyHiddenReviewsExist()
        {
            using (ApplicationDbContext empty = this.database.NewContext())
            {
                Assert.False(await NewService(empty).HasAnyAsync());
            }

            using (ApplicationDbContext context = this.database.NewContext())
            {
                context.Reviews.Add(Review("Hidden", visible: false, givenOn: new DateOnly(2026, 12, 1)));
                await context.SaveChangesAsync();
            }

            using (ApplicationDbContext hiddenOnly = this.database.NewContext())
            {
                Assert.False(await NewService(hiddenOnly).HasAnyAsync());
            }

            using (ApplicationDbContext context = this.database.NewContext())
            {
                context.Reviews.Add(Review("Visible", visible: true, givenOn: new DateOnly(2026, 12, 2)));
                await context.SaveChangesAsync();
            }

            using ApplicationDbContext withVisible = this.database.NewContext();
            Assert.True(await NewService(withVisible).HasAnyAsync());
        }

        [Fact]
        public async Task GetAllReturnsOnlyVisibleReviewsNewestFirstWithValidPageLinks()
        {
            await this.SeedAsync();

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Place surrey = await context.Places.SingleAsync(x => x.Slug == PlaceSlugs.Surrey);
                Service system = await context.Services.SingleAsync(x => x.Slug == ServiceSlugs.CustomSystem);
                PortfolioProject live = await context.PortfolioProjects.SingleAsync(x => x.Slug == "plumbing-handyman-surrey");

                context.Reviews.AddRange(
                    new Review
                    {
                        AuthorName = "Older Owner",
                        Town = "Guildford",
                        Job = "Small website",
                        Text = "Clear and fast.",
                        GivenOn = new DateOnly(2026, 11, 10),
                        IsVisible = true,
                    },
                    new Review
                    {
                        AuthorName = "Newer Owner",
                        Town = "Epsom",
                        Job = "Booking system",
                        Text = "Takes bookings every day.",
                        GivenOn = new DateOnly(2026, 12, 5),
                        IsVisible = true,
                        Place = surrey,
                        Service = system,
                        PortfolioProject = live,
                    },
                    Review("Hidden Owner", visible: false, givenOn: new DateOnly(2026, 12, 9)));

                await context.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            IReadOnlyList<ReviewCardViewModel> all = await NewService(fresh).GetAllAsync();

            Assert.Equal(new[] { "Newer Owner", "Older Owner" }, all.Select(x => x.AuthorName));
            Assert.Equal("December 2026", all[0].GivenOnText);
            Assert.Equal(PlaceSlugs.Surrey, all[0].Place?.Slug);
            Assert.Equal(ServiceSlugs.CustomSystem, all[0].Service?.Slug);
            Assert.Equal("plumbing-handyman-surrey", all[0].Project?.Slug);

            IReadOnlyList<ReviewCardViewModel> surreyReviews = await NewService(fresh).GetForPlaceAsync(PlaceSlugs.Surrey);
            ReviewCardViewModel only = Assert.Single(surreyReviews);
            Assert.Equal("Newer Owner", only.AuthorName);
        }

        private static ReviewsService NewService(ApplicationDbContext context)
        {
            return new ReviewsService(
                new EfRepository<Review>(context),
                new PlacesService(new EfDeletableEntityRepository<Place>(context)));
        }

        private static Review Review(string author, bool visible, DateOnly givenOn)
        {
            return new Review
            {
                AuthorName = author,
                Town = "Epsom",
                Job = "Website",
                Text = "Good work.",
                GivenOn = givenOn,
                IsVisible = visible,
            };
        }

        private async Task SeedAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            foreach (ISeeder seeder in new ISeeder[] { new ServicesSeeder(), new AddOnsSeeder(), new SectorsSeeder(), new PlacesSeeder(), new PortfolioProjectsSeeder() })
            {
                await seeder.SeedAsync(context);
                await context.SaveChangesAsync();
            }
        }
    }
}
