namespace DenidimWeb.Services.Data.Portfolio
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Portfolio;

    public interface IPortfolioService
    {
        // The projects the portfolio shows, in the order they are shown. With a sector named,
        // only that sector's.
        Task<IReadOnlyList<PortfolioProjectViewModel>> GetVisibleAsync(string sector = null);

        // The sectors that have at least one project to show, for the filter, in alphabetical
        // order.
        Task<IReadOnlyList<string>> GetSectorsAsync();
    }
}
