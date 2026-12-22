namespace DenidimWeb.Services.Data.Reviews
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Reviews;

    public class ReviewsPageService : IReviewsPageService
    {
        private readonly IReviewsService reviews;

        public ReviewsPageService(IReviewsService reviews)
        {
            this.reviews = reviews;
        }

        public async Task<ReviewsPageViewModel> GetAsync()
        {
            IReadOnlyList<ReviewCardViewModel> items = await this.reviews.GetAllAsync();
            if (items.Count == 0)
            {
                return null;
            }

            return new ReviewsPageViewModel
            {
                MetaTitle = "Reviews",
                MetaDescription = "Real reviews from UK business owners whose websites and systems were built by Denidim Web Services, each with their name, town and the job done.",
                Reviews = items,
                Call = new CallViewModel { Label = "Reviews" },
            };
        }
    }
}
