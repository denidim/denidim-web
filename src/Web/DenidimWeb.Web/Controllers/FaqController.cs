namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Faq;
    using DenidimWeb.Web.ViewModels.Faq;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class FaqController : BaseController
    {
        private readonly IFaqPageService faqPage;

        public FaqController(IFaqPageService faqPage)
        {
            this.faqPage = faqPage;
        }

        [HttpGet(SiteAddresses.Faq)]
        public async Task<IActionResult> Index()
        {
            FaqPageViewModel model = await this.faqPage.GetAsync();

            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "Faq", null, this.Request.Scheme));

            return this.View(model);
        }
    }
}
