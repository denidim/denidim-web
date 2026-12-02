namespace DenidimWeb.Services.Data.Home
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Home;

    public interface IHomePageService
    {
        // Everything the home page shows that is not written in the page itself.
        Task<HomePageViewModel> GetAsync();
    }
}
