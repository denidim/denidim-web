namespace DenidimWeb.Services.Data.Reviews
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Reviews;

    public interface IReviewsService
    {
        Task<bool> HasAnyAsync();

        Task<IReadOnlyList<ReviewCardViewModel>> GetAllAsync();

        Task<IReadOnlyList<ReviewCardViewModel>> GetForPlaceAsync(string placeSlug);
    }
}
