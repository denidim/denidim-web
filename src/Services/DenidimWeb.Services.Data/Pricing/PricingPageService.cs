namespace DenidimWeb.Services.Data.Pricing
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Pricing;
    using DenidimWeb.Web.ViewModels.Services;

    // Puts the model of the list of prices together from what the other services know: the
    // services, the levels of support and the add-ons. The page has one model and the
    // controller makes one call, as for the home page.
    public class PricingPageService : IPricingPageService
    {
        private readonly IServicesService services;
        private readonly IPriceListService priceList;

        public PricingPageService(IServicesService services, IPriceListService priceList)
        {
            this.services = services;
            this.priceList = priceList;
        }

        public async Task<PricingPageViewModel> GetAsync()
        {
            ServicePricesViewModel prices = await this.services.GetPricesAsync();

            return new PricingPageViewModel
            {
                // The page is not kept in the database, so its title and its description are
                // written here, the description around the prices it names.
                MetaTitle = "Website Prices: Every Service and Add-on in One List",
                MetaDescription = "Every price in one list: websites from " + prices.Website + ", websites with booking from " + prices.WebsiteWithBooking + ", online shops from " + prices.OnlineShop + ", support from " + prices.Support + " a month, and each add-on.",
                Services = await this.services.GetListAsync(),
                SupportLevels = await this.priceList.GetSupportLevelsAsync(),
                AddOns = await this.priceList.GetAddOnsAsync(),
                Prices = prices,
                Call = new CallViewModel { Label = "Websites from " + prices.Website },
            };
        }
    }
}
