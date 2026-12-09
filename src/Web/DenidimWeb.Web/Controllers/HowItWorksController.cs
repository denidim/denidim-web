namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Pages;
    using DenidimWeb.Web.ViewModels.Pages;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class HowItWorksController : BaseController
    {
        private readonly IHowItWorksPageService howItWorksPage;

        public HowItWorksController(IHowItWorksPageService howItWorksPage)
        {
            this.howItWorksPage = howItWorksPage;
        }

        [HttpGet(SiteAddresses.HowItWorks)]
        public async Task<IActionResult> Index()
        {
            HowItWorksPageViewModel model = await this.howItWorksPage.GetAsync();

            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "HowItWorks", null, this.Request.Scheme));

            return this.View(model);
        }
    }
}
