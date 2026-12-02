namespace DenidimWeb.Services.Data.Services
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Services;

    public interface IServicePageService
    {
        // The page of the service whose address ends in this slug. Null when there is no such
        // page: no service has the slug, the service is hidden or deleted, or its page has no
        // text yet.
        Task<ServicePageViewModel> GetAsync(string slug);
    }
}
