namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The Reviews page through the whole stack: hidden until at least one real review exists,
    // then shown with its footer link.
    public class ReviewsPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/reviews";

        private readonly SqliteWebApplicationFactory server;

        public ReviewsPageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task WithNoVisibleReviewsThePageIsNotFoundAndOmittedFromTheFooter()
        {
            HttpClient client = this.server.CreateClient();

            HttpResponseMessage response = await client.GetAsync(Address);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var foot = PageParts.Of(await client.GetStringAsync("/"), "footer");
            Assert.DoesNotContain("href=\"/reviews\"", foot);
        }

        [Fact]
        public async Task OnceAVisibleReviewExistsThePageOpensAndTheFooterLinksToIt()
        {
            using var isolated = new SqliteWebApplicationFactory();
            HttpClient client = isolated.CreateClient();

            // Boot the host first so the seeding finishes before adding the review.
            _ = await client.GetAsync("/");

            using (IServiceScope scope = isolated.Services.CreateScope())
            {
                ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                Place surrey = await database.Places.SingleAsync(x => x.Slug == PlaceSlugs.Surrey);
                PortfolioProject live = await database.PortfolioProjects.SingleAsync(x => x.Slug == "plumbing-handyman-surrey");

                database.Reviews.Add(new Review
                {
                    AuthorName = "Alex Smith",
                    Town = "Guildford",
                    Job = "Booking system",
                    Text = "Clear quotes and reliable bookings from day one.",
                    GivenOn = new DateOnly(2026, 12, 1),
                    IsVisible = true,
                    PlaceId = surrey.Id,
                    PortfolioProjectId = live.Id,
                });

                await database.SaveChangesAsync();
            }

            HttpResponseMessage response = await client.GetAsync(Address);
            var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Single(Regex.Matches(html, "<h1[ >]"));
            Assert.Contains("What our customers say.", PageParts.Of(html, "h1"));
            Assert.Contains("<title>[DEVELOPMENT] Reviews - Denidim Web Services</title>", html);
            Assert.Contains("<link rel=\"canonical\" href=\"http://localhost/reviews\" />", html);

            var main = PageParts.Of(html, "main");
            Assert.Contains("Alex Smith", main);
            Assert.Contains("Guildford", main);
            Assert.Contains("Clear quotes and reliable bookings from day one.", main);
            Assert.Contains("href=\"/work/plumbing-handyman-surrey\"", main);
            Assert.Contains("href=\"/web-design/surrey\"", main);

            var foot = PageParts.Of(html, "footer");
            Assert.Contains("href=\"/reviews\"", foot);
        }
    }
}
