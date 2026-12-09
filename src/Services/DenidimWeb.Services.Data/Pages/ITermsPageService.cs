namespace DenidimWeb.Services.Data.Pages
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Pages;

    public interface ITermsPageService
    {
        Task<TermsPageViewModel> GetAsync();
    }
}
