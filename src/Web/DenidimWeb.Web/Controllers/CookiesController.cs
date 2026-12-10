namespace DenidimWeb.Web.Controllers
{
    using DenidimWeb.Services.Data.Pages;
    using DenidimWeb.Web.Services.Counts;
    using DenidimWeb.Web.ViewModels.Pages;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class CookiesController : BaseController
    {
        private readonly ICookiesPageService cookiesPage;

        public CookiesController(ICookiesPageService cookiesPage)
        {
            this.cookiesPage = cookiesPage;
        }

        [HttpGet(SiteAddresses.Cookies)]
        public IActionResult Index()
        {
            CookiesPageViewModel model = this.cookiesPage.Get(!SiteCounting.IsMarkedNotCounted(this.Request));

            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "Cookies", null, this.Request.Scheme));

            return this.View(model);
        }
    }
}
