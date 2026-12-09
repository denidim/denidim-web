namespace DenidimWeb.Services.Data.Reviews
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Reviews;

    using Microsoft.EntityFrameworkCore;

    // Reads visible customer reviews, newest first, and attaches links only to pages that are
    // currently visible.
    public class ReviewsService : IReviewsService
    {
        private readonly IRepository<Review> reviews;
        private readonly IPlacesService places;

        public ReviewsService(IRepository<Review> reviews, IPlacesService places)
        {
            this.reviews = reviews;
            this.places = places;
        }

        public Task<bool> HasAnyAsync()
        {
            return this.reviews.AllAsNoTracking().AnyAsync(x => x.IsVisible);
        }

        public Task<IReadOnlyList<ReviewCardViewModel>> GetAllAsync()
        {
            return this.CardsAsync(this.reviews.AllAsNoTracking().Where(x => x.IsVisible));
        }

        public Task<IReadOnlyList<ReviewCardViewModel>> GetForPlaceAsync(string placeSlug)
        {
            string wanted = placeSlug?.Trim();

            return this.CardsAsync(this.reviews.AllAsNoTracking().Where(x => x.IsVisible && x.Place != null && x.Place.Slug == wanted));
        }

        private static ReviewCardViewModel Card(Review review, ISet<string> placesWithPage)
        {
            Service service = review.Service;
            PortfolioProject project = review.PortfolioProject;
            Place place = review.Place;

            return new ReviewCardViewModel
            {
                AuthorName = review.AuthorName,
                Town = review.Town,
                Job = review.Job,
                Text = review.Text,
                GivenOnText = review.GivenOn.ToString("MMMM yyyy", CultureInfo.InvariantCulture),
                Service = service != null && service.IsVisible && !service.IsDeleted && !string.IsNullOrEmpty(service.Lede)
                    ? new PageLinkViewModel { Name = service.Name, Slug = service.Slug }
                    : null,
                Project = project != null && project.IsVisible && !project.IsDeleted
                    ? new PageLinkViewModel { Name = project.Name, Slug = project.Slug }
                    : null,
                Place = place != null && placesWithPage.Contains(place.Slug)
                    ? new PageLinkViewModel { Name = place.Name, Slug = place.Slug }
                    : null,
            };
        }

        private async Task<IReadOnlyList<ReviewCardViewModel>> CardsAsync(IQueryable<Review> query)
        {
            List<Review> rows = await query
                .Include(x => x.Service)
                .Include(x => x.PortfolioProject)
                .Include(x => x.Place)
                .OrderByDescending(x => x.GivenOn)
                .ThenByDescending(x => x.Id)
                .ToListAsync();

            if (rows.Count == 0)
            {
                return Array.Empty<ReviewCardViewModel>();
            }

            HashSet<string> placesWithPage = (await this.places.GetLinksAsync())
                .Select(x => x.Slug)
                .ToHashSet();

            return rows.Select(x => Card(x, placesWithPage)).ToList();
        }
    }
}
