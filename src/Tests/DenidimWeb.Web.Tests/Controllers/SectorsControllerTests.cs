namespace DenidimWeb.Web.Tests.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Sectors;
    using DenidimWeb.Web.Controllers;
    using DenidimWeb.Web.ViewModels.Sectors;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    using Moq;

    using Xunit;

    // The controller of the pages of the kinds of business, built directly with its service
    // mocked. It only hands the view what the service put together, tells the layout the page's
    // title, and answers "not found" when there is no page, so that is what is tested here. No
    // database.
    public class SectorsControllerTests
    {
        [Fact]
        public async Task AKindsPageGivesItsViewTheModelAndNamesItsTitle()
        {
            var model = new SectorPageViewModel
            {
                MetaTitle = "Garage Website Design",
                MetaDescription = "A website for an independent garage.",
                Slug = "garages",
            };
            var sectorPage = new Mock<ISectorPageService>();
            sectorPage.Setup(x => x.GetAsync("garages")).ReturnsAsync(model);

            SectorsController controller = NewController(sectorPage.Object);

            IActionResult result = await controller.Details("garages");

            ViewResult view = Assert.IsType<ViewResult>(result);
            Assert.Same(model, view.Model);
            Assert.Equal("Garage Website Design", controller.ViewData["Title"]);
            Assert.Equal("A website for an independent garage.", controller.ViewData["MetaDescription"]);
        }

        // A kind with no page, or a slug no kind has, answers "not found", not an empty page.
        [Fact]
        public async Task AKindTheServiceDoesNotFindIsNotFound()
        {
            var sectorPage = new Mock<ISectorPageService>();
            sectorPage.Setup(x => x.GetAsync(It.IsAny<string>())).ReturnsAsync((SectorPageViewModel)null);

            SectorsController controller = NewController(sectorPage.Object);

            IActionResult result = await controller.Details("no-such-kind");

            Assert.IsType<NotFoundResult>(result);
        }

        // The controller asks for an address and the scheme of the request, so it is given a
        // request and an address helper that answers nothing.
        private static SectorsController NewController(ISectorPageService sectorPage)
        {
            return new SectorsController(sectorPage)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
                Url = Mock.Of<IUrlHelper>(),
            };
        }
    }
}
