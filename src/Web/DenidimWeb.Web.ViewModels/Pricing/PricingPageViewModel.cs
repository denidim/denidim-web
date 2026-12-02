namespace DenidimWeb.Web.ViewModels.Pricing
{
    using System.Collections.Generic;

    using DenidimWeb.Web.ViewModels.Services;

    // Everything the list of prices shows that is not written in the page itself.
    //
    // A list that is empty is left off the page with its heading.
    public class PricingPageViewModel
    {
        // The title and the description a search engine shows for the page. The description
        // names prices, so it is put together from the data and not typed.
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // The services and their prices, as rows.
        public ServiceListViewModel Services { get; set; }

        // The levels of the monthly support, each with what a month of it costs.
        public IReadOnlyList<SupportLevelViewModel> SupportLevels { get; set; }

        // What can be added to a service for a price of its own, each with the services it
        // goes with.
        public IReadOnlyList<AddOnViewModel> AddOns { get; set; }

        // The prices the page's sentences name.
        public ServicePricesViewModel Prices { get; set; }

        // The call the page ends with.
        public CallViewModel Call { get; set; }
    }
}
