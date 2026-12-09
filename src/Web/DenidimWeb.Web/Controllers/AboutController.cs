namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Pages;
    using DenidimWeb.Web.ViewModels.Pages;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class AboutController : BaseController
    {
        private readonly IAboutPageService aboutPage;

        public AboutController(IAboutPageService aboutPage)
        {
            this.aboutPage = aboutPage;
        }

        [HttpGet(SiteAddresses.About)]
        public async Task<IActionResult> Index()
        {
            AboutPageViewModel model = await this.aboutPage.GetAsync();

            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "About", null, this.Request.Scheme));

            return this.View(model);
        }
    }
}
