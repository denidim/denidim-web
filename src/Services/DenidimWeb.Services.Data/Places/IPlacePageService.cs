namespace DenidimWeb.Services.Data.Places
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Places;

    public interface IPlacePageService
    {
        Task<PlacePageViewModel> GetAsync(string slug);
    }
}
