namespace DenidimWeb.Services.Data.Pricing
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Services;

    // What has a price and is not a service: it is a line on more than one page, so it is read
    // in one place.
    public interface IPriceListService
    {
        // The levels of the monthly support, in their order, each with what a month of it
        // covers and what a month costs.
        Task<IReadOnlyList<SupportLevelViewModel>> GetSupportLevelsAsync();

        // The add-ons that are shown, in their order, each with its price and the services it
        // can be added to.
        Task<IReadOnlyList<AddOnViewModel>> GetAddOnsAsync();
    }
}
