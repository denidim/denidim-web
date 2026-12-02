namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Pricing;
    using DenidimWeb.Web.ViewModels.Pricing;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class PricingController : BaseController
    {
        private readonly IPricingPageService pricingPage;

        public PricingController(IPricingPageService pricingPage)
        {
            this.pricingPage = pricingPage;
        }

        // Every price in one list. Its address is written out and not left to the default
        // route, which would make it /Pricing: an address is kept for good once it is public.
        [HttpGet(SiteAddresses.Pricing)]
        public async Task<IActionResult> Index()
        {
            PricingPageViewModel model = await this.pricingPage.GetAsync();

            // The title says what the page lists, and nothing follows it: with the business's
            // name after it, it would not fit in a search result.
            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "Pricing", null, this.Request.Scheme),
                titleEnding: PageTitle.NoEnding);

            return this.View(model);
        }
    }
}
