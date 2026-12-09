namespace DenidimWeb.Web.Controllers
{
    using DenidimWeb.Services.Data.Pages;
    using DenidimWeb.Web.ViewModels.Pages;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class PrivacyController : BaseController
    {
        private readonly IPrivacyPageService privacyPage;

        public PrivacyController(IPrivacyPageService privacyPage)
        {
            this.privacyPage = privacyPage;
        }

        [HttpGet(SiteAddresses.Privacy)]
        public IActionResult Index()
        {
            PrivacyPageViewModel model = this.privacyPage.Get();

            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "Privacy", null, this.Request.Scheme));

            return this.View(model);
        }
    }
}
