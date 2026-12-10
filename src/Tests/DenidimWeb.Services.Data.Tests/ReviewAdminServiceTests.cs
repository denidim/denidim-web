namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Web.ViewModels.Administration.Reviews;

    using Xunit;

    // The reviews in the admin panel, on a real database: the list of them, shown and hidden.
    public sealed class ReviewAdminServiceTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The panel lists the hidden ones too: a review that is not on the site is still the
        // business's to show, edit or delete. The order is the one /reviews shows.
        [Fact]
        public async Task TheListHoldsShownAndHiddenReviewsTheNewestFirst()
        {
            await this.SaveAsync(Review("Older Example", new DateOnly(2026, 10, 2), shown: true));
            await this.SaveAsync(Review("Newest Example", new DateOnly(2026, 12, 8), shown: false));
            await this.SaveAsync(Review("Middle Example", new DateOnly(2026, 11, 20), shown: true));

            ReviewListViewModel list = await this.GetListAsync();

            Assert.Equal(new[] { "Newest Example", "Middle Example", "Older Example" }, list.Rows.Select(row => row.AuthorName));
            Assert.Equal(new[] { "Hidden", "Shown", "Shown" }, list.Rows.Select(row => row.State));
            Assert.Equal("8 Dec 2026", list.Rows[0].GivenOn);
            Assert.Equal("2026-12-08", list.Rows[0].GivenOnMachine);
            Assert.Equal("3 reviews, the newest first.", list.Summary);
        }

        [Fact]
        public async Task AnEmptyListSaysThereAreNone()
        {
            ReviewListViewModel list = await this.GetListAsync();

            Assert.Empty(list.Rows);
            Assert.Equal("No reviews yet.", list.Summary);
        }

        private static ReviewAdminService NewService(ApplicationDbContext context)
        {
            return new ReviewAdminService(new EfRepository<Review>(context));
        }

        private static Review Review(string author, DateOnly givenOn, bool shown)
        {
            return new Review
            {
                AuthorName = author,
                Town = "Epsom",
                Job = "A website for a bakery",
                Text = "Good work.",
                GivenOn = givenOn,
                IsVisible = shown,
            };
        }

        private async Task<int> SaveAsync(Review review)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.Reviews.Add(review);
            await context.SaveChangesAsync();
            return review.Id;
        }

        private async Task<ReviewListViewModel> GetListAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await NewService(context).GetListAsync();
        }
    }
}
