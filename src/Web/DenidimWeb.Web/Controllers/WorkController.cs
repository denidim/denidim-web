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

        public WorkController(IWorkPageService workPage)
        {
            this.workPage = workPage;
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
    }
}
