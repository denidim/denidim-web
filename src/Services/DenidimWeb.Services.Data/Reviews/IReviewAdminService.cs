namespace DenidimWeb.Services.Data.Reviews
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Administration.Reviews;

    // The reviews in the admin panel. What the public pages show is IReviewsService's work: they
    // read only the reviews this one marks as shown.
    public interface IReviewAdminService
    {
        // Every review, shown and hidden, the newest first.
        Task<ReviewListViewModel> GetListAsync();
    }
}
