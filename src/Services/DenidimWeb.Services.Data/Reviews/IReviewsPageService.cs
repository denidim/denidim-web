namespace DenidimWeb.Services.Data.Reviews
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Reviews;

    public interface IReviewsPageService
    {
        Task<ReviewsPageViewModel> GetAsync();
    }
}
