namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Web.ViewModels.Administration.Reviews;

    using Microsoft.AspNetCore.Mvc;

    // The reviews: the list of them, shown and hidden. The public site has a controller of the
    // same name, the one /reviews is drawn by. Every action here therefore names its address
    // from AdminAddresses and never leads by an action's name, which could land on the public
    // one.
    public class ReviewsController : AdministrationController
    {
        // Carries the line of what was just done across the redirect back to the list.
        private const string NoticeKey = "ReviewsNotice";

        private readonly IReviewAdminService reviews;

        public ReviewsController(IReviewAdminService reviews)
        {
            this.reviews = reviews;
        }

        [HttpGet(AdminAddresses.Reviews)]
        public async Task<IActionResult> Index()
        {
            ReviewListViewModel model = await this.reviews.GetListAsync();
            model.Notice = this.TempData[NoticeKey] as string;

            this.SetPageMeta("Reviews", description: null, canonical: null);
            return this.View(model);
        }
    }
}
