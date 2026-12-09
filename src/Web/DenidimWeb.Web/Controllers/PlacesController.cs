namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Web.ViewModels.Places;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class PlacesController : BaseController
    {
        private readonly IPlacePageService placePage;

        public PlacesController(IPlacePageService placePage)
        {
            this.placePage = placePage;
        }

        [HttpGet(SiteAddresses.PlacesStart + "/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            PlacePageViewModel model = await this.placePage.GetAsync(slug);
            if (model == null)
            {
                return this.NotFound();
            }

            // Standalone search title, matching service and sector pages.
            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Details), "Places", new { slug = model.Slug }, this.Request.Scheme),
                titleEnding: PageTitle.NoEnding);

            return this.View(model);
        }
    }
}
