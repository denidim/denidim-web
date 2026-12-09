namespace DenidimWeb.Web.Tests.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Web.Controllers;
    using DenidimWeb.Web.ViewModels.Reviews;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    using Moq;

    using Xunit;

    // The controller of /reviews, built directly with its service mocked. It hands the view
    // what the service put together, tells the layout the page's title, and answers "not found"
    // while there is no review to show. No database.
    public class ReviewsControllerTests
    {
        [Fact]
        public async Task ThePageGivesItsViewTheModelAndNamesItsTitle()
        {
            var model = new ReviewsPageViewModel
            {
                MetaTitle = "Reviews",
                MetaDescription = "Real reviews from UK business owners.",
            };
            var reviewsPage = new Mock<IReviewsPageService>();
            reviewsPage.Setup(x => x.GetAsync()).ReturnsAsync(model);

            ReviewsController controller = NewController(reviewsPage.Object);

            IActionResult result = await controller.Index();

            ViewResult view = Assert.IsType<ViewResult>(result);
            Assert.Same(model, view.Model);
            Assert.Equal("Reviews", controller.ViewData["Title"]);
            Assert.Equal("Real reviews from UK business owners.", controller.ViewData["MetaDescription"]);
        }

        // With no visible review the page answers "not found", not an empty page: a page of
        // reviews with none on it tells a visitor nobody has a good word to say.
        [Fact]
        public async Task WithNoReviewToShowThePageIsNotFound()
        {
            var reviewsPage = new Mock<IReviewsPageService>();
            reviewsPage.Setup(x => x.GetAsync()).ReturnsAsync((ReviewsPageViewModel)null);

            ReviewsController controller = NewController(reviewsPage.Object);

            IActionResult result = await controller.Index();

            Assert.IsType<NotFoundResult>(result);
        }

        // The controller asks for an address and the scheme of the request, so it is given a
        // request and an address helper that answers nothing.
        private static ReviewsController NewController(IReviewsPageService reviewsPage)
        {
            return new ReviewsController(reviewsPage)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
                Url = Mock.Of<IUrlHelper>(),
            };
        }
    }
}
