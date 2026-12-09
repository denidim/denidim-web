namespace DenidimWeb.Services.Data.Pages
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Pages;

    // The page of every step of a website job. Its words are in its view; what is put together
    // here is its title, its description and the prices its steps name.
    public class HowItWorksPageService : IHowItWorksPageService
    {
        private readonly IServicesService services;

        public HowItWorksPageService(IServicesService services)
        {
            this.services = services;
        }

        public async Task<HowItWorksPageViewModel> GetAsync()
        {
            return new HowItWorksPageViewModel
            {
                MetaTitle = "How It Works",
                MetaDescription = "How a website from Denidim Web Services comes together: a free homepage concept, a fixed price in writing, two rounds of changes, launch, and two months of support included.",
                Prices = await this.services.GetPricesAsync(),
                Call = new CallViewModel { Label = "How it goes" },
            };
        }
    }
}
