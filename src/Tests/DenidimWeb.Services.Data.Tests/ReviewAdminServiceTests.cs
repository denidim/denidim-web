namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Data.Seeding;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Web.ViewModels.Administration.Reviews;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging.Abstractions;

    using Xunit;

    // The reviews in the admin panel, on a real database: the list of them, shown and hidden,
    // a review added and edited with its ties to a service, an example and a place, shown and
    // hidden, deleted, and counted for the dashboard.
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

        // A new review is given today in the UK, not in UTC: the two differ by a day for an
        // hour each night in summer.
        [Fact]
        public void ANewFormIsGivenTodayInTheUkAndShown()
        {
            using ApplicationDbContext context = this.database.NewContext();

            ReviewInputModel form = NewService(context).NewForm();

            Assert.Equal(DateOnly.FromDateTime(UkTime.FromUtc(DateTime.UtcNow)), form.GivenOn);
            Assert.True(form.IsVisible);
        }

        // Each list offers what a review can be tied to by its name, the hidden rows among them,
        // and never a deleted one.
        [Fact]
        public async Task TheChoicesAreInTheOrderOfTheirNamesAndLeaveOutTheDeleted()
        {
            await this.SeedAsync();
            string deleted;
            using (ApplicationDbContext context = this.database.NewContext())
            {
                Place place = await context.Places.OrderBy(row => row.Id).FirstAsync();
                place.IsDeleted = true;
                deleted = place.Slug;
                await context.SaveChangesAsync();
            }

            ReviewChoicesViewModel choices;
            using (ApplicationDbContext context = this.database.NewContext())
            {
                choices = await NewService(context).GetChoicesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            Assert.Equal(fresh.Services.Select(row => row.Name).AsEnumerable().Order(StringComparer.Ordinal), choices.Services.Select(choice => choice.Name));
            Assert.Equal(fresh.PortfolioProjects.Count(), choices.Examples.Count);
            Assert.DoesNotContain(choices.Places, choice => choice.Slug == deleted);
            Assert.Equal(choices.Places.Select(choice => choice.Name).Order(StringComparer.Ordinal), choices.Places.Select(choice => choice.Name));
        }

        // Spaces typed around a word are not kept, and a tie is saved as the row the slug names.
        [Fact]
        public async Task WhatIsSavedIsWhatWasTypedTrimmedWithItsTies()
        {
            await this.SeedAsync();
            string example = await this.FirstExampleSlugAsync();
            ReviewInputModel form = Form("  Sarah K.  ");
            form.Town = " Guildford ";
            form.Text = "  Quick and clear.\nWould use again.  ";
            form.ServiceSlug = ServiceSlugs.CustomSystem;
            form.ExampleSlug = example;
            form.PlaceSlug = " " + PlaceSlugs.Surrey + " ";

            ReviewSaveResult result = await this.CreateAsync(form);

            using ApplicationDbContext fresh = this.database.NewContext();
            Review saved = await fresh.Reviews
                .Include(review => review.Service)
                .Include(review => review.PortfolioProject)
                .Include(review => review.Place)
                .SingleAsync();
            Assert.True(result.Succeeded);
            Assert.Equal("Sarah K.", saved.AuthorName);
            Assert.Equal("Guildford", saved.Town);
            Assert.Equal("Quick and clear.\nWould use again.", saved.Text);
            Assert.Equal(new DateOnly(2026, 12, 8), saved.GivenOn);
            Assert.False(saved.IsVisible);
            Assert.Equal(ServiceSlugs.CustomSystem, saved.Service.Slug);
            Assert.Equal(example, saved.PortfolioProject.Slug);
            Assert.Equal(PlaceSlugs.Surrey, saved.Place.Slug);
        }

        [Fact]
        public async Task AChoiceLeftEmptyIsNoTie()
        {
            await this.SeedAsync();
            ReviewInputModel form = Form("Untied Example");
            form.ServiceSlug = string.Empty;
            form.ExampleSlug = "   ";
            form.PlaceSlug = null;

            ReviewSaveResult result = await this.CreateAsync(form);

            using ApplicationDbContext fresh = this.database.NewContext();
            Review saved = await fresh.Reviews.SingleAsync();
            Assert.True(result.Succeeded);
            Assert.Null(saved.ServiceId);
            Assert.Null(saved.PortfolioProjectId);
            Assert.Null(saved.PlaceId);
        }

        // A slug with no row, or with a deleted one, would tie the review to nothing the site
        // shows. The form says so under the box, and nothing is saved.
        [Fact]
        public async Task ATieToARowThatIsNotThereIsRefusedUnderItsBox()
        {
            await this.SeedAsync();
            string deleted;
            using (ApplicationDbContext context = this.database.NewContext())
            {
                PortfolioProject project = await context.PortfolioProjects.OrderBy(row => row.Id).FirstAsync();
                project.IsDeleted = true;
                deleted = project.Slug;
                await context.SaveChangesAsync();
            }

            ReviewInputModel form = Form("Refused Example");
            form.ServiceSlug = "no-such-service";
            form.ExampleSlug = deleted;
            form.PlaceSlug = PlaceSlugs.Surrey;

            ReviewSaveResult result = await this.CreateAsync(form);

            using ApplicationDbContext fresh = this.database.NewContext();
            Assert.False(result.Succeeded);
            Assert.Equal(ReviewRules.ChoiceGoneMessage, result.Refusals[nameof(ReviewInputModel.ServiceSlug)]);
            Assert.Equal(ReviewRules.ChoiceGoneMessage, result.Refusals[nameof(ReviewInputModel.ExampleSlug)]);
            Assert.False(result.Refusals.ContainsKey(nameof(ReviewInputModel.PlaceSlug)));
            Assert.Empty(fresh.Reviews);
        }

        // The form of a review holds what was saved, its ties by their slugs, so that saving it
        // again unchanged changes nothing.
        [Fact]
        public async Task AReviewsFormHoldsWhatWasSaved()
        {
            await this.SeedAsync();
            ReviewInputModel typed = Form("Edited Example");
            typed.PlaceSlug = PlaceSlugs.Surrey;
            await this.CreateAsync(typed);
            int id = await this.OnlyIdAsync();

            ReviewInputModel form;
            using (ApplicationDbContext context = this.database.NewContext())
            {
                form = await NewService(context).GetForEditAsync(id);
            }

            Assert.Equal("Edited Example", form.AuthorName);
            Assert.Equal(new DateOnly(2026, 12, 8), form.GivenOn);
            Assert.Equal(PlaceSlugs.Surrey, form.PlaceSlug);
            Assert.Null(form.ServiceSlug);
            Assert.Null(form.ExampleSlug);
        }

        [Fact]
        public async Task ANumberWithNoReviewHasNoForm()
        {
            using ApplicationDbContext context = this.database.NewContext();

            Assert.Null(await NewService(context).GetForEditAsync(404));
        }

        [Fact]
        public async Task AnEditIsSavedOverTheReviewAndCanUntieIt()
        {
            await this.SeedAsync();
            ReviewInputModel typed = Form("Before Example");
            typed.PlaceSlug = PlaceSlugs.Surrey;
            await this.CreateAsync(typed);
            int id = await this.OnlyIdAsync();

            ReviewInputModel edited = Form("After Example");
            edited.IsVisible = true;
            ReviewSaveResult result;
            using (ApplicationDbContext context = this.database.NewContext())
            {
                result = await NewService(context).UpdateAsync(id, edited);
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            Review saved = await fresh.Reviews.SingleAsync();
            Assert.True(result.Succeeded);
            Assert.Equal("After Example", saved.AuthorName);
            Assert.True(saved.IsVisible);
            Assert.Null(saved.PlaceId);
        }

        [Fact]
        public async Task EditingANumberWithNoReviewSaysSo()
        {
            using ApplicationDbContext context = this.database.NewContext();

            ReviewSaveResult result = await NewService(context).UpdateAsync(404, Form("Nobody Example"));

            Assert.False(result.Found);
            Assert.False(result.Succeeded);
        }

        // The buttons of the list change whether the site shows a review, and nothing else.
        [Fact]
        public async Task ShowingAndHidingChangesOnlyWhetherTheSiteShowsIt()
        {
            var id = await this.SaveAsync(Review("Switched Example", new DateOnly(2026, 12, 8), shown: false));

            bool shown;
            using (ApplicationDbContext context = this.database.NewContext())
            {
                shown = await NewService(context).SetVisibleAsync(id, shown: true);
            }

            using (ApplicationDbContext fresh = this.database.NewContext())
            {
                Review saved = await fresh.Reviews.SingleAsync();
                Assert.True(shown);
                Assert.True(saved.IsVisible);
                Assert.Equal("Switched Example", saved.AuthorName);
            }

            using (ApplicationDbContext context = this.database.NewContext())
            {
                await NewService(context).SetVisibleAsync(id, shown: false);
            }

            using ApplicationDbContext after = this.database.NewContext();
            Assert.False((await after.Reviews.SingleAsync()).IsVisible);
        }

        [Fact]
        public async Task ShowingANumberWithNoReviewSaysSo()
        {
            using ApplicationDbContext context = this.database.NewContext();

            Assert.False(await NewService(context).SetVisibleAsync(404, shown: true));
        }

        // The page that asks before a delete says whose review it is, in the list's own words.
        [Fact]
        public async Task OneReviewIsGivenAsTheListShowsIt()
        {
            var id = await this.SaveAsync(Review("Asked Example", new DateOnly(2026, 12, 8), shown: true));

            using ApplicationDbContext context = this.database.NewContext();
            ReviewRowViewModel row = await NewService(context).GetRowAsync(id);

            Assert.Equal("Asked Example", row.AuthorName);
            Assert.Equal("8 Dec 2026", row.GivenOn);
            Assert.Equal("Shown", row.State);
            Assert.Null(await NewService(context).GetRowAsync(404));
        }

        // A review holds a person's name, so a deleted one is gone from the table, not hidden
        // in it. The others stay.
        [Fact]
        public async Task ADeletedReviewIsGoneFromTheTableAndTheOthersStay()
        {
            var goneId = await this.SaveAsync(Review("Gone Example", new DateOnly(2026, 12, 7), shown: true));
            var keptId = await this.SaveAsync(Review("Kept Example", new DateOnly(2026, 12, 8), shown: true));

            bool deleted;
            using (ApplicationDbContext context = this.database.NewContext())
            {
                deleted = await NewService(context).DeleteAsync(goneId);
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            Assert.True(deleted);
            Assert.Equal(new[] { keptId }, fresh.Reviews.Select(review => review.Id).ToArray());
        }

        [Fact]
        public async Task TheFiguresCountTheShownAndTheHidden()
        {
            await this.SaveAsync(Review("Shown Example", new DateOnly(2026, 12, 6), shown: true));
            await this.SaveAsync(Review("Hidden Example", new DateOnly(2026, 12, 7), shown: false));
            await this.SaveAsync(Review("Also Hidden Example", new DateOnly(2026, 12, 8), shown: false));

            using ApplicationDbContext context = this.database.NewContext();
            ReviewFiguresViewModel figures = await NewService(context).GetFiguresAsync();

            Assert.Equal(1, figures.Shown);
            Assert.Equal(2, figures.Hidden);
        }

        [Fact]
        public async Task DeletingANumberWithNoReviewSaysSo()
        {
            using ApplicationDbContext context = this.database.NewContext();

            Assert.False(await NewService(context).DeleteAsync(404));
        }

        private static ReviewAdminService NewService(ApplicationDbContext context)
        {
            return new ReviewAdminService(
                new EfRepository<Review>(context),
                new EfDeletableEntityRepository<Service>(context),
                new EfDeletableEntityRepository<PortfolioProject>(context),
                new EfDeletableEntityRepository<Place>(context),
                NullLogger<ReviewAdminService>.Instance);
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

        // A form as the panel sends it once it is valid, hidden and tied to nothing.
        private static ReviewInputModel Form(string author)
        {
            return new ReviewInputModel
            {
                AuthorName = author,
                Town = "Epsom",
                Job = "A website for a bakery",
                Text = "Good work.",
                GivenOn = new DateOnly(2026, 12, 8),
                IsVisible = false,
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

        private async Task<ReviewSaveResult> CreateAsync(ReviewInputModel form)
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await NewService(context).CreateAsync(form);
        }

        private async Task<int> OnlyIdAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await context.Reviews.Select(review => review.Id).SingleAsync();
        }

        private async Task<string> FirstExampleSlugAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await context.PortfolioProjects.OrderBy(row => row.Id).Select(row => row.Slug).FirstAsync();
        }

        // The rows a review can be tied to, as the site starts with them.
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
