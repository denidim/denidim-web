namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Services;
    using DenidimWeb.Web.ViewModels.Services;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class ServicesController : BaseController
    {
        private readonly IAllServicesPageService allServices;
        private readonly IServicePageService servicePage;

        public ServicesController(IAllServicesPageService allServices, IServicePageService servicePage)
        {
            this.allServices = allServices;
            this.servicePage = servicePage;
        }

        // The list of all the services. Its address is the one every service's own address
        // starts with.
        [HttpGet(SiteAddresses.Services)]
        public async Task<IActionResult> Index()
        {
            AllServicesPageViewModel model = await this.allServices.GetAsync();

            // The title says what is sold and for whom, and nothing follows it: with the
            // business's name after it, it would not fit in a search result.
            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "Services", null, this.Request.Scheme),
                titleEnding: PageTitle.NoEnding);

            return this.View(model);
        }

        // The page of one service. Its address is written here and not left to the default
        // route, which would make it /Services/Details/...: an address is kept for good once it
        // is public, so it is spelt out where it can be seen.
        [HttpGet("/services/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            ServicePageViewModel model = await this.servicePage.GetAsync(slug);
            if (model == null)
            {
                return this.NotFound();
            }

            // The title says what is sold and from what price, and nothing follows it: with the
            // business's name after it, the longer titles would not fit in a search result.
            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Details), "Services", new { slug = model.Service.Slug }, this.Request.Scheme),
                titleEnding: PageTitle.NoEnding);

            return this.View(model);
        }
    }
}
