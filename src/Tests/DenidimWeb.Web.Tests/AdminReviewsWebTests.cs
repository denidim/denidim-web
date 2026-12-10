namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Net.Http;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;

    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The reviews in the admin panel, through the whole stack. A stranger is sent to the sign-in
    // page from every address here by the gate's own test (AdministrationGateWebTests), which
    // walks them all.
    public class AdminReviewsWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public AdminReviewsWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // A hidden review is listed too, and says that it is hidden.
        [Fact]
        public async Task TheListShowsAReviewAndWhetherTheSiteShowsIt()
        {
            HttpClient client = await this.server.SignedInClientAsync();
            await this.SaveAsync("Hidden Listed");

            var list = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Reviews));

            Assert.Contains("aria-current=\"page\">Reviews</a>", list);
            Assert.Matches(">Hidden</span>\\s*<span class=\"admin-from\"><strong>Hidden Listed</strong><small>Epsom · A website for a bakery</small>", list);
        }

        // Saved hidden, so that no test of this class turns /reviews on for another.
        private async Task<int> SaveAsync(string author)
        {
            using IServiceScope scope = this.server.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var review = new Review
            {
                AuthorName = author,
                Town = "Epsom",
                Job = "A website for a bakery",
                Text = "Good work.",
                GivenOn = new DateOnly(2026, 12, 8),
                IsVisible = false,
            };

            database.Reviews.Add(review);
            await database.SaveChangesAsync();
            return review.Id;
        }
    }
}
