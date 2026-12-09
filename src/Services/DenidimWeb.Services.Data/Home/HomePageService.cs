namespace DenidimWeb.Services.Data.Home
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Business;
    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Home;
    using DenidimWeb.Web.ViewModels.Services;

    // Puts the home page's model together from what the other services know. The page has one
    // model and the controller makes one call, so what the page needs is listed in one place.
    public class HomePageService : IHomePageService
    {
        private readonly IServicesService services;
        private readonly IPortfolioService portfolio;
        private readonly IBusinessRecord business;

        public HomePageService(IServicesService services, IPortfolioService portfolio, IBusinessRecord business)
        {
            this.services = services;
            this.portfolio = portfolio;
            this.business = business;
        }

        public async Task<HomePageViewModel> GetAsync()
        {
            ServicePricesViewModel prices = await this.services.GetPricesAsync();

            return new HomePageViewModel
            {
                // The home page is not a page kept in the database, so its title and its
                // description are written here, around the price they name.
                MetaTitle = "Web Design for UK Businesses, from " + prices.Website,
                MetaDescription = "Websites from " + prices.Website + ", booking systems, online shops and custom software for UK businesses. One fixed price in writing. Once it is paid, everything is yours.",
                Cards = await this.portfolio.GetCardsAsync(),
                Services = await this.services.GetListAsync(),
                Prices = prices,
                Call = new CallViewModel { Label = "Websites from " + prices.Website },
                BusinessRecord = this.business.BuildOrganization(),
                SiteRecord = this.business.BuildSite(),
            };
        }
    }
}
