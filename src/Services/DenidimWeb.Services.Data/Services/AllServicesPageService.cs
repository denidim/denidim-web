namespace DenidimWeb.Services.Data.Services
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Services;

    // Puts the model of the list of all the services together from what the services know.
    // The page has one model and the controller makes one call, as for the home page.
    public class AllServicesPageService : IAllServicesPageService
    {
        private readonly IServicesService services;

        public AllServicesPageService(IServicesService services)
        {
            this.services = services;
        }

        public async Task<AllServicesPageViewModel> GetAsync()
        {
            ServicePricesViewModel prices = await this.services.GetPricesAsync();

            return new AllServicesPageViewModel
            {
                // The page is not kept in the database, so its title and its description are
                // written here, the description around the price it names.
                MetaTitle = "Websites, Shops and Booking Systems for Small UK Firms",
                MetaDescription = "Websites from " + prices.Website + ", websites with booking, online shops and custom systems for small UK firms. Support, local SEO and social media by the month.",
                Services = await this.services.GetListAsync(),
                Prices = prices,
                Call = new CallViewModel { Label = "Websites from " + prices.Website },
            };
        }
    }
}
