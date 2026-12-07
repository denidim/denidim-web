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

    // The controller of the example sites, built directly with its service mocked. It only
    // hands the view what the service put together and tells the layout the page's title, so
    // that is what is tested here. No database.
    public class WorkControllerTests
    {
        [Fact]
        public async Task TheListGivesItsViewTheModelAndNamesItsTitle()
        {
            var model = new WorkPageViewModel { MetaTitle = "Example Websites", MetaDescription = "Websites we built." };
            var workPage = new Mock<IWorkPageService>();
            workPage.Setup(x => x.GetAsync()).ReturnsAsync(model);

            WorkController controller = NewController(workPage.Object);

            IActionResult result = await controller.Index();

            ViewResult view = Assert.IsType<ViewResult>(result);
            Assert.Same(model, view.Model);
            Assert.Equal("Example Websites", controller.ViewData["Title"]);
            Assert.Equal("Websites we built.", controller.ViewData["MetaDescription"]);
        }

        // The controller asks for addresses and the scheme of the request, so it is given a
        // request and an address helper that answers nothing.
        private static WorkController NewController(IWorkPageService workPage)
        {
            return new WorkController(workPage)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
                Url = Mock.Of<IUrlHelper>(),
            };
        }
    }
}
