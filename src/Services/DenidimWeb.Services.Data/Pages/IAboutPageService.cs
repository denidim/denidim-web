namespace DenidimWeb.Services.Data.Pages
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Pages;

    public interface IAboutPageService
    {
        Task<AboutPageViewModel> GetAsync();
    }
}
