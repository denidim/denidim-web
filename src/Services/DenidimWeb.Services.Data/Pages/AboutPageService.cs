namespace DenidimWeb.Services.Data.Pages
{
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Pages;
    using DenidimWeb.Web.ViewModels.Services;

    public class AboutPageService : IAboutPageService
    {
        private readonly IServicesService services;
        private readonly IPlacesService places;

        public AboutPageService(IServicesService services, IPlacesService places)
        {
            this.services = services;
            this.places = places;
        }

        public async Task<AboutPageViewModel> GetAsync()
        {
            ServicePricesViewModel prices = await this.services.GetPricesAsync();
            PageLinkViewModel surrey = (await this.places.GetLinksAsync())
                .FirstOrDefault(x => x.Slug == PlaceSlugs.Surrey);

            return new AboutPageViewModel
            {
                MetaTitle = "About",
                MetaDescription = "Denidim Web Services builds fast, custom websites, online booking systems and shops for UK businesses from Surrey. Fixed prices, pay once and own everything.",
                Prices = prices,
                SurreyPlace = surrey,
                Call = new CallViewModel { Label = "About Denidim Web" },
            };
        }
    }
}
