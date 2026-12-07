namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Web.ViewModels.Portfolio;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class WorkController : BaseController
    {
        private readonly IWorkPageService workPage;
        private readonly IExamplePageService examplePage;

        public WorkController(IWorkPageService workPage, IExamplePageService examplePage)
        {
            this.workPage = workPage;
            this.examplePage = examplePage;
        }

        // The list of the example sites. Its address is the one every example's own address
        // starts with.
        [HttpGet(SiteAddresses.Work)]
        public async Task<IActionResult> Index()
        {
            WorkPageViewModel model = await this.workPage.GetAsync();

            // The title is short enough to carry the business's name after it.
            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "Work", null, this.Request.Scheme));

            return this.View(model);
        }

        // The page of one example. Its address is written here and not left to the default
        // route, which would make it /Work/Details/...: an address is kept for good once it is
        // public, so it is spelt out where it can be seen.
        [HttpGet("/work/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            ExamplePageViewModel model = await this.examplePage.GetAsync(slug);
            if (model == null)
            {
                return this.NotFound();
            }

            // The title is followed by the business's name, as on the list. The address is
            // built from the example's own slug, whatever the link spelt.
            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Details), "Work", new { slug = model.Example.Slug }, this.Request.Scheme));

            return this.View(model);
        }
    }
}
