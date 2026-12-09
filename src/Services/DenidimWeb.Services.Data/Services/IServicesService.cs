namespace DenidimWeb.Services.Data.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Services;

    public interface IServicesService
    {
        // The services that have a page (ServicePageRule), in the order they are sold in, each
        // as a link: its name and the slug its page's address ends in.
        Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync();

        // The services that are shown, in the order they are sold in and in their two groups,
        // each as a row: its number, its name, the line under it and its price.
        Task<ServiceListViewModel> GetListAsync();

        // The prices a page names inside its sentences, worked out from the services' prices.
        Task<ServicePricesViewModel> GetPricesAsync();
    }
}
