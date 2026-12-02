namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Services.Data.Home;
    using DenidimWeb.Web.ViewModels.Home;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class HomeController : BaseController
    {
        private readonly IHomePageService homePage;

        public HomeController(IHomePageService homePage)
        {
            this.homePage = homePage;
        }

        public async Task<IActionResult> Index()
        {
            HomePageViewModel model = await this.homePage.GetAsync();

            // The title says what is sold and from what price, so it ends with the business's
            // short name: with the full one it is longer than a search result shows.
            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "Home", null, this.Request.Scheme),
                titleEnding: GlobalConstants.ShortName);

            return this.View(model);
        }
    }
}
