namespace DenidimWeb.Services.Data.Sectors
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels;

    public interface ISectorsService
    {
        // The kinds of business that have a page (SectorPageRule), in their own order, each as
        // a link: its name and the slug its page's address ends in.
        Task<IReadOnlyList<PageLinkViewModel>> GetLinksAsync();
    }
}
