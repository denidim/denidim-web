namespace DenidimWeb.Services.Data.Pages
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Pages;
    using DenidimWeb.Web.ViewModels.Services;

    public class AboutPageService : IAboutPageService
    {
        private readonly IServicesService services;

        public AboutPageService(IServicesService services)
        {
            this.services = services;
        }

        public async Task<AboutPageViewModel> GetAsync()
        {
            ServicePricesViewModel prices = await this.services.GetPricesAsync();

            return new AboutPageViewModel
            {
                MetaTitle = "About",
                MetaDescription = "Denidim Web Services builds fast, custom websites, online booking systems and shops for UK businesses from Surrey. Fixed prices, pay once and own everything.",
                Prices = prices,
                Call = new CallViewModel { Label = "About Denidim Web" },
            };
        }
    }
}
