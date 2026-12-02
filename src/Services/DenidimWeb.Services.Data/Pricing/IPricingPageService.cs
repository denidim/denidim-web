namespace DenidimWeb.Services.Data.Pricing
{
    using System.Threading.Tasks;

    using DenidimWeb.Web.ViewModels.Pricing;

    public interface IPricingPageService
    {
        // Everything the list of prices shows that is not written in the page itself.
        Task<PricingPageViewModel> GetAsync();
    }
}
