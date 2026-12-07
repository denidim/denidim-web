namespace DenidimWeb.Web.Tests.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Portfolio;
    using DenidimWeb.Web.Controllers;
    using DenidimWeb.Web.ViewModels.Portfolio;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    using Moq;

    using Xunit;

    // The controller of the example sites, built directly with its services mocked. It only
    // hands the view what a service put together, tells the layout the page's title, and
    // answers "not found" when there is no page, so that is what is tested here. No database.
    public class WorkControllerTests
    {
        [Fact]
        public async Task TheListGivesItsViewTheModelAndNamesItsTitle()
        {
            var model = new WorkPageViewModel { MetaTitle = "Example Websites", MetaDescription = "Websites we built." };
            var workPage = new Mock<IWorkPageService>();
            workPage.Setup(x => x.GetAsync()).ReturnsAsync(model);

            WorkController controller = NewController(workPage.Object, Mock.Of<IExamplePageService>());

            IActionResult result = await controller.Index();

            ViewResult view = Assert.IsType<ViewResult>(result);
            Assert.Same(model, view.Model);
            Assert.Equal("Example Websites", controller.ViewData["Title"]);
            Assert.Equal("Websites we built.", controller.ViewData["MetaDescription"]);
        }

        [Fact]
        public async Task AnExamplesPageGivesItsViewTheModelAndNamesItsTitle()
        {
            var model = new ExamplePageViewModel
            {
                MetaTitle = "Three Ramps Garage",
                Example = new ExampleCardViewModel { Slug = "three-ramps-garage" },
            };
            var examplePage = new Mock<IExamplePageService>();
            examplePage.Setup(x => x.GetAsync("three-ramps-garage")).ReturnsAsync(model);

            WorkController controller = NewController(Mock.Of<IWorkPageService>(), examplePage.Object);

            IActionResult result = await controller.Details("three-ramps-garage");

            ViewResult view = Assert.IsType<ViewResult>(result);
            Assert.Same(model, view.Model);
            Assert.Equal("Three Ramps Garage", controller.ViewData["Title"]);
        }

        // A slug no shown example has answers "not found", not an empty page.
        [Fact]
        public async Task AnExampleTheServiceDoesNotFindIsNotFound()
        {
            var examplePage = new Mock<IExamplePageService>();
            examplePage.Setup(x => x.GetAsync(It.IsAny<string>())).ReturnsAsync((ExamplePageViewModel)null);

            WorkController controller = NewController(Mock.Of<IWorkPageService>(), examplePage.Object);

            IActionResult result = await controller.Details("no-such-site");

            Assert.IsType<NotFoundResult>(result);
        }

        // The controller asks for addresses and the scheme of the request, so it is given a
        // request and an address helper that answers nothing.
        private static WorkController NewController(IWorkPageService workPage, IExamplePageService examplePage)
        {
            return new WorkController(workPage, examplePage)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
                Url = Mock.Of<IUrlHelper>(),
            };
        }
    }
}
