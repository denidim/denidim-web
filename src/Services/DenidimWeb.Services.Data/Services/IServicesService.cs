namespace DenidimWeb.Services.Data.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels;

    public interface IServicesService
    {
        // The services that are shown, in the order they are sold in, each as a link: its name
        // and the slug its page's address ends in.
        Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync();
    }
}
