namespace DenidimWeb.Services.Data.Reviews
{
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels.Administration.Reviews;

    using Microsoft.EntityFrameworkCore;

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

        public ReviewAdminService(IRepository<Review> reviews)
        {
            this.reviews = reviews;
        }

        // The same order as the public pages, so the list reads as /reviews does.
        public async Task<ReviewListViewModel> GetListAsync()
        {
            var rows = await this.reviews.AllAsNoTracking()
                .OrderByDescending(review => review.GivenOn)
                .ThenByDescending(review => review.Id)
                .Select(review => new
                {
                    review.Id,
                    review.GivenOn,
                    review.AuthorName,
                    review.Town,
                    review.Job,
                    review.IsVisible,
                })
                .ToListAsync();

            return new ReviewListViewModel
            {
                Summary = SummaryOf(rows.Count),
                Rows = rows
                    .Select(row => new ReviewRowViewModel
                    {
                        Id = row.Id,
                        GivenOn = row.GivenOn.ToString(ShownFormat, CultureInfo.InvariantCulture),
                        GivenOnMachine = row.GivenOn.ToString(MachineFormat, CultureInfo.InvariantCulture),
                        AuthorName = row.AuthorName,
                        Town = row.Town,
                        Job = row.Job,
                        IsVisible = row.IsVisible,
                    })
                    .ToList(),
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
    }
}
