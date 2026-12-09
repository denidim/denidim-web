namespace DenidimWeb.Web.Tests.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Places;
    using DenidimWeb.Web.Controllers;
    using DenidimWeb.Web.ViewModels.Places;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    using Moq;

    using Xunit;

    // The controller of the pages of places, built directly with its service mocked. It only
    // hands the view what the service put together, tells the layout the page's title, and
    // answers "not found" when there is no page, so that is what is tested here. No database.
    public class PlacesControllerTests
    {
        [Fact]
        public async Task APlacesPageGivesItsViewTheModelAndNamesItsTitleWithNothingAfterIt()
        {
            var model = new PlacePageViewModel
            {
                MetaTitle = "Web Design in Surrey, Pay Once and Own It",
                MetaDescription = "Websites for Surrey businesses.",
                Slug = "surrey",
            };
            var placePage = new Mock<IPlacePageService>();
            placePage.Setup(x => x.GetAsync("surrey")).ReturnsAsync(model);

            PlacesController controller = NewController(placePage.Object);

            IActionResult result = await controller.Details("surrey");

            ViewResult view = Assert.IsType<ViewResult>(result);
            Assert.Same(model, view.Model);
            Assert.Equal("Web Design in Surrey, Pay Once and Own It", controller.ViewData["Title"]);
            Assert.Equal("Websites for Surrey businesses.", controller.ViewData["MetaDescription"]);
            Assert.Equal(PageTitle.NoEnding, controller.ViewData["TitleEnding"]);
        }

        // A place with no local proof, or a slug no place has, answers "not found", not an empty
        // page: a town page with nothing true to say would be a doorway page.
        [Fact]
        public async Task APlaceTheServiceDoesNotFindIsNotFound()
        {
            var placePage = new Mock<IPlacePageService>();
            placePage.Setup(x => x.GetAsync(It.IsAny<string>())).ReturnsAsync((PlacePageViewModel)null);

            PlacesController controller = NewController(placePage.Object);

            IActionResult result = await controller.Details("no-such-place");

            Assert.IsType<NotFoundResult>(result);
        }

        // The controller asks for an address and the scheme of the request, so it is given a
        // request and an address helper that answers nothing.
        private static PlacesController NewController(IPlacePageService placePage)
        {
            return new PlacesController(placePage)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
                Url = Mock.Of<IUrlHelper>(),
            };
        }
    }
}
