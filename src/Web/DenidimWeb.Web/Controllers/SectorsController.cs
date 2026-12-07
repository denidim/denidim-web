namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Web.ViewModels.Sectors;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class SectorsController : BaseController
    {
        private readonly ISectorPageService sectorPage;

        public SectorsController(ISectorPageService sectorPage)
        {
            this.sectorPage = sectorPage;
        }

        // The page of one kind of business. Its address is written here and not left to the
        // default route, which would make it /Sectors/Details/...: an address is kept for good
        // once it is public, so it is spelt out where it can be seen. What it starts with is
        // the one the links use (SiteAddresses).
        [HttpGet(SiteAddresses.SectorsStart + "/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            SectorPageViewModel model = await this.sectorPage.GetAsync(slug);
            if (model == null)
            {
                return this.NotFound();
            }

            // The title is the search the page is written for, with the price, and nothing
            // follows it: with the business's name after it, it would not fit in a search
            // result. The address is built from the kind's own slug, whatever the link spelt.
            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Details), "Sectors", new { slug = model.Slug }, this.Request.Scheme),
                titleEnding: PageTitle.NoEnding);

            return this.View(model);
        }
    }
}
