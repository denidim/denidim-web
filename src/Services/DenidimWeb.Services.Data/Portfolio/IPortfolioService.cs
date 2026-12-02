namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Portfolio;

    public interface IPortfolioService
    {
        // The projects the portfolio shows, in the order they are shown. With a kind of
        // business named by its slug, only the projects shown under it.
        Task<IReadOnlyList<PortfolioProjectViewModel>> GetVisibleAsync(string sectorSlug = null);

        // The kinds of business that have at least one project to show, in their own order.
        Task<IReadOnlyList<PageLinkViewModel>> GetSectorsAsync();
    }
}
