namespace DenidimWeb.Services.Data.Services
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Services;

    public interface IAllServicesPageService
    {
        // Everything the list of all the services shows that is not written in the page itself.
        Task<AllServicesPageViewModel> GetAsync();
    }
}
