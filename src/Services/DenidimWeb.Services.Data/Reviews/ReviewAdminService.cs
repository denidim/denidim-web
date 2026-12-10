namespace DenidimWeb.Services.Data.Reviews
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels.Administration.Reviews;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    // The reviews in the admin panel. A review is shown on the site only when it is marked so,
    // and the public pages ask nothing else: /reviews, its link in the footer and its line in
    // the sitemap come on with the first review shown here, and go with the last one hidden.
    public class ReviewAdminService : IReviewAdminService
    {
        // "8 Dec 2026". The invariant culture writes the month in English whatever the server's
        // own culture is.
        private const string ShownFormat = "d MMM yyyy";

        // The day itself, for a time element's datetime attribute.
        private const string MachineFormat = "yyyy-MM-dd";

        private readonly IRepository<Review> reviews;
        private readonly IDeletableEntityRepository<Service> services;
        private readonly IDeletableEntityRepository<PortfolioProject> projects;
        private readonly IDeletableEntityRepository<Place> places;
        private readonly ILogger<ReviewAdminService> logger;

        public ReviewAdminService(
            IRepository<Review> reviews,
            IDeletableEntityRepository<Service> services,
            IDeletableEntityRepository<PortfolioProject> projects,
            IDeletableEntityRepository<Place> places,
            ILogger<ReviewAdminService> logger)
        {
            this.reviews = reviews;
            this.services = services;
            this.projects = projects;
            this.places = places;
            this.logger = logger;
        }

        // The same order as the public pages, so the list reads as /reviews does.
        public async Task<ReviewListViewModel> GetListAsync()
        {
            List<Review> rows = await this.reviews.AllAsNoTracking()
                .OrderByDescending(review => review.GivenOn)
                .ThenByDescending(review => review.Id)
                .ToListAsync();

            return new ReviewListViewModel
            {
                Summary = SummaryOf(rows.Count),
                Rows = rows.Select(RowOf).ToList(),
            };
        }

        public async Task<ReviewRowViewModel> GetRowAsync(int id)
        {
            Review review = await this.reviews.AllAsNoTracking().FirstOrDefaultAsync(review => review.Id == id);
            return review == null ? null : RowOf(review);
        }

        public ReviewInputModel NewForm()
        {
            return new ReviewInputModel
            {
                GivenOn = DateOnly.FromDateTime(UkTime.FromUtc(DateTime.UtcNow)),
                IsVisible = true,
            };
        }

        // A tie to a row that has since been deleted reads as no tie: the form shows "None"
        // there, and saving keeps it so.
        public Task<ReviewInputModel> GetForEditAsync(int id)
        {
            return this.reviews.AllAsNoTracking()
                .Where(review => review.Id == id)
                .Select(review => new ReviewInputModel
                {
                    AuthorName = review.AuthorName,
                    Town = review.Town,
                    Job = review.Job,
                    Text = review.Text,
                    GivenOn = review.GivenOn,
                    IsVisible = review.IsVisible,
                    ServiceSlug = review.Service.Slug,
                    ExampleSlug = review.PortfolioProject.Slug,
                    PlaceSlug = review.Place.Slug,
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ReviewChoicesViewModel> GetChoicesAsync()
        {
            return new ReviewChoicesViewModel
            {
                Services = await ChoicesOfAsync(this.services.AllAsNoTracking()),
                Examples = await ChoicesOfAsync(this.projects.AllAsNoTracking()),
                Places = await ChoicesOfAsync(this.places.AllAsNoTracking()),
            };
        }

        public async Task<ReviewSaveResult> CreateAsync(ReviewInputModel input)
        {
            Ties ties = await this.TiesOfAsync(input);
            if (ties.Refusals.Count > 0)
            {
                return ReviewSaveResult.Refused(ties.Refusals);
            }

            var review = new Review();
            Fill(review, input, ties);

            await this.reviews.AddAsync(review);
            await this.reviews.SaveChangesAsync();
            return ReviewSaveResult.Saved();
        }

        public async Task<ReviewSaveResult> UpdateAsync(int id, ReviewInputModel input)
        {
            Review review = await this.reviews.All().FirstOrDefaultAsync(review => review.Id == id);
            if (review == null)
            {
                return ReviewSaveResult.NotFound();
            }

            Ties ties = await this.TiesOfAsync(input);
            if (ties.Refusals.Count > 0)
            {
                return ReviewSaveResult.Refused(ties.Refusals);
            }

            Fill(review, input, ties);

            await this.reviews.SaveChangesAsync();
            return ReviewSaveResult.Saved();
        }

        public async Task<bool> SetVisibleAsync(int id, bool shown)
        {
            Review review = await this.reviews.All().FirstOrDefaultAsync(review => review.Id == id);
            if (review == null)
            {
                return false;
            }

            review.IsVisible = shown;
            await this.reviews.SaveChangesAsync();
            return true;
        }

        // A review holds a person's name and has no "deleted" mark, so deleting takes the row
        // out of the table. The log keeps its number only: nothing the customer wrote.
        public async Task<bool> DeleteAsync(int id)
        {
            Review review = await this.reviews.All().FirstOrDefaultAsync(review => review.Id == id);
            if (review == null)
            {
                return false;
            }

            this.reviews.Delete(review);
            await this.reviews.SaveChangesAsync();

            this.logger.LogInformation("Review {ReviewId} was deleted in the admin panel.", id);
            return true;
        }

        public async Task<ReviewFiguresViewModel> GetFiguresAsync()
        {
            IQueryable<Review> all = this.reviews.AllAsNoTracking();

            return new ReviewFiguresViewModel
            {
                Shown = await all.CountAsync(review => review.IsVisible),
                Hidden = await all.CountAsync(review => !review.IsVisible),
            };
        }

        private static ReviewRowViewModel RowOf(Review review)
        {
            return new ReviewRowViewModel
            {
                Id = review.Id,
                GivenOn = review.GivenOn.ToString(ShownFormat, CultureInfo.InvariantCulture),
                GivenOnMachine = review.GivenOn.ToString(MachineFormat, CultureInfo.InvariantCulture),
                AuthorName = review.AuthorName,
                Town = review.Town,
                Job = review.Job,
                IsVisible = review.IsVisible,
            };
        }

        private static string SummaryOf(int count)
        {
            return count switch
            {
                0 => "No reviews yet.",
                1 => "1 review.",
                _ => count.ToString(CultureInfo.InvariantCulture) + " reviews, the newest first.",
            };
        }

        private static async Task<IReadOnlyList<ReviewChoiceViewModel>> ChoicesOfAsync<TPage>(IQueryable<TPage> rows)
            where TPage : SitePage
        {
            return await rows
                .OrderBy(row => row.Name)
                .Select(row => new ReviewChoiceViewModel { Slug = row.Slug, Name = row.Name })
                .ToListAsync();
        }

        // The row with the slug, by its number. Nothing chosen is no tie. A slug with no row, one
        // deleted while the form was open or never one of its choices, is refused under its box.
        private static async Task<int?> IdOfAsync<TPage>(IQueryable<TPage> rows, string slug, string box, IDictionary<string, string> refusals)
            where TPage : SitePage
        {
            var wanted = slug?.Trim();
            if (string.IsNullOrEmpty(wanted))
            {
                return null;
            }

            int? id = await rows
                .Where(row => row.Slug == wanted)
                .Select(row => (int?)row.Id)
                .FirstOrDefaultAsync();
            if (id == null)
            {
                refusals[box] = ReviewRules.ChoiceGoneMessage;
            }

            return id;
        }

        // What was typed, trimmed. The form has checked that every box but the three ties is
        // filled in.
        private static void Fill(Review review, ReviewInputModel input, Ties ties)
        {
            review.AuthorName = input.AuthorName.Trim();
            review.Town = input.Town.Trim();
            review.Job = input.Job.Trim();
            review.Text = input.Text.Trim();
            review.GivenOn = input.GivenOn.Value;
            review.IsVisible = input.IsVisible;
            review.ServiceId = ties.ServiceId;
            review.PortfolioProjectId = ties.ProjectId;
            review.PlaceId = ties.PlaceId;
        }

        private async Task<Ties> TiesOfAsync(ReviewInputModel input)
        {
            var refusals = new Dictionary<string, string>();

            return new Ties(
                await IdOfAsync(this.services.AllAsNoTracking(), input.ServiceSlug, nameof(ReviewInputModel.ServiceSlug), refusals),
                await IdOfAsync(this.projects.AllAsNoTracking(), input.ExampleSlug, nameof(ReviewInputModel.ExampleSlug), refusals),
                await IdOfAsync(this.places.AllAsNoTracking(), input.PlaceSlug, nameof(ReviewInputModel.PlaceSlug), refusals),
                refusals);
        }

        // The rows a review is tied to, by their numbers, and the boxes whose row is not there.
        private sealed record Ties(int? ServiceId, int? ProjectId, int? PlaceId, IReadOnlyDictionary<string, string> Refusals);
    }
}
