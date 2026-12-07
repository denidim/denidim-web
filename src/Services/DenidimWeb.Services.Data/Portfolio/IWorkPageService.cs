namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Portfolio;

    public interface IWorkPageService
    {
        // Everything the list of the example sites shows that is not written in the page
        // itself.
        Task<WorkPageViewModel> GetAsync();
    }
}
