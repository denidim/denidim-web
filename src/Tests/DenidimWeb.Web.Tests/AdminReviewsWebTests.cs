namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;

    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The reviews in the admin panel, through the whole stack: a review added, shown and hidden
    // there is what the public pages show. A stranger is sent to the sign-in page from every
    // address here by the gate's own test (AdministrationGateWebTests), which walks them all.
    //
    // The tests of this class share one database, so each leaves every review it made hidden:
    // a shown one would turn /reviews on for another test.
    public class AdminReviewsWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public AdminReviewsWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // A hidden review is listed too, says that it is hidden, and leads to its own page.
        [Fact]
        public async Task TheListShowsAReviewAndWhetherTheSiteShowsIt()
        {
            HttpClient client = await this.server.SignedInClientAsync();
            var id = await this.SaveAsync("Hidden Listed");

            var list = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Reviews));

            Assert.Contains("aria-current=\"page\">Reviews</a>", list);
            Assert.Matches(">Hidden</span>\\s*<span class=\"admin-from\"><strong><a class=\"admin-link\" href=\"" + AdminAddresses.Review(id) + "\">Hidden Listed</a></strong><small>Epsom · A website for a bakery</small>", list);
        }

        // The public pages read only the shown reviews, so the first one shown here turns on
        // /reviews, its link in the footer and its line in the sitemap, and hiding it turns them
        // off. Each save lands back on the panel's list: the public controller has the same
        // name, and a redirect by an action's name could land on /reviews instead.
        [Fact]
        public async Task AReviewShownThroughThePanelTurnsOnItsPageAndHiddenAgainTurnsItOff()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            HttpResponseMessage added = await FormPages.PostAsync(client, AdminAddresses.NewReview, Fields("Shown Through Panel", shown: true));
            var afterAdding = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Reviews));
            HttpResponseMessage shownPage = await client.GetAsync("/reviews");
            var shownFooter = PageParts.Of(await client.GetStringAsync("/"), "footer");
            var shownSitemap = await client.GetStringAsync("/sitemap.xml");

            Assert.Equal(HttpStatusCode.Redirect, added.StatusCode);
            Assert.Equal(AdminAddresses.Reviews, added.Headers.Location.OriginalString);
            Assert.Contains("The review is saved and on the site.", afterAdding);
            Assert.Equal(HttpStatusCode.OK, shownPage.StatusCode);
            Assert.Contains("Shown Through Panel", await FormPages.PageOf(shownPage));
            Assert.Contains("href=\"/reviews\"", shownFooter);
            Assert.Contains("/reviews</loc>", shownSitemap);

            var id = this.IdOf("Shown Through Panel");
            HttpResponseMessage hidden = await FormPages.PostAsync(client, AdminAddresses.Review(id), Fields("Shown Through Panel", shown: false));
            var afterHiding = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Reviews));
            HttpResponseMessage hiddenPage = await client.GetAsync("/reviews");
            var hiddenFooter = PageParts.Of(await client.GetStringAsync("/"), "footer");
            var hiddenSitemap = await client.GetStringAsync("/sitemap.xml");

            Assert.Equal(HttpStatusCode.Redirect, hidden.StatusCode);
            Assert.Equal(AdminAddresses.Reviews, hidden.Headers.Location.OriginalString);
            Assert.Contains("The review is saved. It is hidden until you show it.", afterHiding);
            Assert.Equal(HttpStatusCode.NotFound, hiddenPage.StatusCode);
            Assert.DoesNotContain("href=\"/reviews\"", hiddenFooter);
            Assert.DoesNotContain("/reviews</loc>", hiddenSitemap);
        }

        // The buttons of the list do the same as the tick box, and land back on the list.
        [Fact]
        public async Task TheListsButtonsShowAndHideAReview()
        {
            HttpClient client = await this.server.SignedInClientAsync();
            var id = await this.SaveAsync("Switched In List");

            var hiddenList = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Reviews));
            HttpResponseMessage shown = await FormPages.PostAsync(client, AdminAddresses.Reviews, AdminAddresses.ShowReview(id), new Dictionary<string, string>());
            var shownList = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Reviews));
            HttpResponseMessage shownPage = await client.GetAsync("/reviews");

            Assert.Contains("action=\"" + AdminAddresses.ShowReview(id) + "\"", hiddenList);
            Assert.Equal(HttpStatusCode.Redirect, shown.StatusCode);
            Assert.Equal(AdminAddresses.Reviews, shown.Headers.Location.OriginalString);
            Assert.Contains("The review is saved and on the site.", shownList);
            Assert.Contains("action=\"" + AdminAddresses.HideReview(id) + "\"", shownList);
            Assert.Equal(HttpStatusCode.OK, shownPage.StatusCode);

            HttpResponseMessage hidden = await FormPages.PostAsync(client, AdminAddresses.Reviews, AdminAddresses.HideReview(id), new Dictionary<string, string>());
            HttpResponseMessage hiddenPage = await client.GetAsync("/reviews");

            Assert.Equal(AdminAddresses.Reviews, hidden.Headers.Location.OriginalString);
            Assert.Equal(HttpStatusCode.NotFound, hiddenPage.StatusCode);
        }

        [Fact]
        public async Task AWrongFormComesBackAsTypedWithEachMessageUnderItsBox()
        {
            HttpClient client = await this.server.SignedInClientAsync();
            Dictionary<string, string> fields = Fields("Typed Example", shown: false);
            fields["Form.Town"] = string.Empty;
            fields["Form.Job"] = new string('j', ReviewRules.JobMaxLength + 1);
            fields["Form.Text"] = string.Empty;
            fields["Form.GivenOn"] = string.Empty;
            fields["Form.PlaceSlug"] = PlaceSlugs.Surrey;

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.NewReview, fields);
            var page = await FormPages.PageOf(answer);

            Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
            Assert.Contains("value=\"Typed Example\"", FormPages.FieldOf(page, "Form_AuthorName"));
            FormPages.AssertWrong(page, "Form_Town", ReviewRules.TownRequiredMessage);
            FormPages.AssertWrong(page, "Form_Job", ReviewRules.TooLongMessage);
            FormPages.AssertWrong(page, "Form_Text", ReviewRules.TextRequiredMessage);
            FormPages.AssertWrong(page, "Form_GivenOn", ReviewRules.GivenOnRequiredMessage);
            Assert.Contains("<option value=\"" + PlaceSlugs.Surrey + "\" selected=\"selected\">", page);
            Assert.Equal(0, this.CountOf("Typed Example"));
        }

        // A choice the form never offered, or one deleted while it was open.
        [Fact]
        public async Task AChoiceThatIsNotThereComesBackWithItsMessage()
        {
            HttpClient client = await this.server.SignedInClientAsync();
            Dictionary<string, string> fields = Fields("Gone Choice Example", shown: false);
            fields["Form.ServiceSlug"] = "no-such-service";

            HttpResponseMessage answer = await FormPages.PostAsync(client, AdminAddresses.NewReview, fields);
            var page = await FormPages.PageOf(answer);

            Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
            FormPages.AssertWrong(page, "Form_ServiceSlug", ReviewRules.ChoiceGoneMessage);
            Assert.Contains("value=\"Gone Choice Example\"", FormPages.FieldOf(page, "Form_AuthorName"));
            Assert.Equal(0, this.CountOf("Gone Choice Example"));
        }

        [Fact]
        public async Task AReviewsPageHoldsItsFormAsSaved()
        {
            HttpClient client = await this.server.SignedInClientAsync();
            var id = await this.SaveAsync("Saved Form Example", PlaceSlugs.Surrey);

            HttpResponseMessage answer = await client.GetAsync(AdminAddresses.Review(id));
            var page = await FormPages.PageOf(answer);

            Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
            Assert.Contains("<h1>Edit the review</h1>", page);
            Assert.Contains("action=\"" + AdminAddresses.Review(id) + "\"", page);
            Assert.Contains("value=\"Saved Form Example\"", FormPages.FieldOf(page, "Form_AuthorName"));
            Assert.Contains("value=\"2026-12-08\"", FormPages.FieldOf(page, "Form_GivenOn"));
            Assert.Contains("<option value=\"" + PlaceSlugs.Surrey + "\" selected=\"selected\">", page);
        }

        // A review's page leads to the page that asks, which names the review, and only its form
        // deletes it. Then the browser is back on the panel's list.
        [Fact]
        public async Task AReviewDeletedThroughThePageThatAsksIsGone()
        {
            HttpClient client = await this.server.SignedInClientAsync();
            var id = await this.SaveAsync("Deleted Example");

            var page = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Review(id)));
            var asking = await FormPages.PageOf(await client.GetAsync(AdminAddresses.DeleteReview(id)));
            var stillThere = this.CountOf("Deleted Example");
            HttpResponseMessage deleted = await FormPages.PostAsync(client, AdminAddresses.DeleteReview(id), new Dictionary<string, string>());
            var list = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Reviews));

            Assert.Contains("href=\"" + AdminAddresses.DeleteReview(id) + "\"", page);
            Assert.Contains("<h1>Delete this review for good?</h1>", asking);
            Assert.Contains("<strong>Deleted Example</strong>, Epsom", asking);
            Assert.Equal(1, stillThere);
            Assert.Equal(HttpStatusCode.Redirect, deleted.StatusCode);
            Assert.Equal(AdminAddresses.Reviews, deleted.Headers.Location.OriginalString);
            Assert.Contains("The review has been deleted for good.", list);
            Assert.Equal(0, this.CountOf("Deleted Example"));
        }

        // On a site of its own, so that the reviews of the other tests are not counted.
        [Fact]
        public async Task TheDashboardCountsTheShownAndTheHiddenAndEachFigureLeadsToTheList()
        {
            using var site = new SqliteWebApplicationFactory();
            HttpClient client = await site.SignedInClientAsync();
            await SaveToAsync(site, "Counted Shown", shown: true);
            await SaveToAsync(site, "Counted Hidden", shown: false);
            await SaveToAsync(site, "Also Counted Hidden", shown: false);

            var dashboard = await FormPages.PageOf(await client.GetAsync(AdminAddresses.Start));

            Assert.Contains("<span class=\"mono\">Reviews shown</span><strong>1</strong>", dashboard);
            Assert.Contains("<span class=\"mono\">Reviews hidden</span><strong>2</strong>", dashboard);
            Assert.Equal(2, Regex.Matches(PageParts.Of(dashboard, "main"), "<a href=\"" + AdminAddresses.Reviews + "\">").Count);
        }

        [Fact]
        public async Task ANumberWithNoReviewAnswersNotFound()
        {
            HttpClient client = await this.server.SignedInClientAsync();

            HttpResponseMessage page = await client.GetAsync(AdminAddresses.Review(999999));
            HttpResponseMessage asking = await client.GetAsync(AdminAddresses.DeleteReview(999999));

            Assert.Equal(HttpStatusCode.NotFound, page.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, asking.StatusCode);
        }

        // The form as a person fills it in, tied to nothing.
        private static Dictionary<string, string> Fields(string author, bool shown)
        {
            return new Dictionary<string, string>
            {
                ["Form.AuthorName"] = author,
                ["Form.Town"] = "Epsom",
                ["Form.Job"] = "A website for a bakery",
                ["Form.Text"] = "Good work.",
                ["Form.GivenOn"] = "2026-12-08",
                ["Form.IsVisible"] = shown ? "true" : "false",
                ["Form.ServiceSlug"] = string.Empty,
                ["Form.ExampleSlug"] = string.Empty,
                ["Form.PlaceSlug"] = string.Empty,
            };
        }

        private static async Task<int> SaveToAsync(SqliteWebApplicationFactory site, string author, bool shown, string placeSlug = null)
        {
            using IServiceScope scope = site.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var review = new Review
            {
                AuthorName = author,
                Town = "Epsom",
                Job = "A website for a bakery",
                Text = "Good work.",
                GivenOn = new DateOnly(2026, 12, 8),
                IsVisible = shown,
                PlaceId = placeSlug == null ? null : database.Places.Single(place => place.Slug == placeSlug).Id,
            };

            database.Reviews.Add(review);
            await database.SaveChangesAsync();
            return review.Id;
        }

        // Saved hidden, so that no test of this class turns /reviews on for another.
        private Task<int> SaveAsync(string author, string placeSlug = null)
        {
            return SaveToAsync(this.server, author, shown: false, placeSlug);
        }

        private int IdOf(string author)
        {
            using IServiceScope scope = this.server.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return database.Reviews.Single(review => review.AuthorName == author).Id;
        }

        private int CountOf(string author)
        {
            using IServiceScope scope = this.server.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return database.Reviews.Count(review => review.AuthorName == author);
        }
    }
}
