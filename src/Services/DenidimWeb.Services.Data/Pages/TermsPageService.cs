namespace DenidimWeb.Services.Data.Pages
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Pages;
    using DenidimWeb.Web.ViewModels.Services;

    public class TermsPageService : ITermsPageService
    {
        private readonly IServicesService services;

        public TermsPageService(IServicesService services)
        {
            this.services = services;
        }

        public async Task<TermsPageViewModel> GetAsync()
        {
            ServicePricesViewModel prices = await this.services.GetPricesAsync();

            return new TermsPageViewModel
            {
                MetaTitle = "Terms",
                MetaDescription = "Plain-English terms for websites, online shops, custom systems and monthly services from Denidim Web Services. Fixed prices, clear stages and full ownership once paid.",
                Prices = prices,
                Call = new CallViewModel { Label = "Terms" },
            };
        }
    }
}
