namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Pages;
    using DenidimWeb.Web.ViewModels.Pages;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class TermsController : BaseController
    {
        private readonly ITermsPageService termsPage;

        public TermsController(ITermsPageService termsPage)
        {
            this.termsPage = termsPage;
        }

        [HttpGet(SiteAddresses.Terms)]
        public async Task<IActionResult> Index()
        {
            TermsPageViewModel model = await this.termsPage.GetAsync();

            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "Terms", null, this.Request.Scheme));

            return this.View(model);
        }
    }
}
