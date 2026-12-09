namespace DenidimWeb.Web.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Web.ViewModels.Reviews;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [AllowAnonymous]
    public class ReviewsController : BaseController
    {
        private readonly IReviewsPageService reviewsPage;

        public ReviewsController(IReviewsPageService reviewsPage)
        {
            this.reviewsPage = reviewsPage;
        }

        [HttpGet(SiteAddresses.Reviews)]
        public async Task<IActionResult> Index()
        {
            ReviewsPageViewModel model = await this.reviewsPage.GetAsync();
            if (model == null)
            {
                return this.NotFound();
            }

            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Index), "Reviews", null, this.Request.Scheme));

            return this.View(model);
        }
    }
}
