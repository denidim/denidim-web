namespace DenidimWeb.Web.Tests.Controllers
{
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Web.Controllers;
    using DenidimWeb.Web.Services.Forms;
    using DenidimWeb.Web.ViewModels.Enquiries;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;

    using Moq;

    using Xunit;

    // The controller of the forms, built directly with its services mocked. It only keeps the
    // order a form is answered in: the form's own rules, the form guard, the save, the
    // redirect. So that order is what is tested here. No database.
    public class EnquiriesControllerTests
    {
        private readonly Mock<IEnquiriesService> enquiries = new Mock<IEnquiriesService>();
        private readonly Mock<IContactPageService> contactPage = new Mock<IContactPageService>();
        private readonly Mock<IFormGuard> formGuard = new Mock<IFormGuard>();

        public EnquiriesControllerTests()
        {
            this.contactPage
                .Setup(x => x.GetAsync(It.IsAny<ContactInputModel>(), It.IsAny<bool>(), It.IsAny<string>()))
                .ReturnsAsync((ContactInputModel form, bool sent, string problem) => new ContactPageViewModel
                {
                    MetaTitle = "Contact",
                    MetaDescription = "Get in touch.",
                    Form = form,
                    Sent = sent,
                    Problem = problem,
                });
        }

        [Fact]
        public async Task ThePageOpensWithItsFormAndNamesItsTitle()
        {
            EnquiriesController controller = this.NewController();

            IActionResult result = await controller.Contact();

            ContactPageViewModel model = Assert.IsType<ContactPageViewModel>(Assert.IsType<ViewResult>(result).Model);
            Assert.False(model.Sent);
            Assert.Equal("Contact", controller.ViewData["Title"]);
            Assert.Equal("Get in touch.", controller.ViewData["MetaDescription"]);
        }

        // A form that is wrong comes back as typed. The guard is not asked and nothing is
        // saved: the guard's check of Cloudflare would be spent on a form that goes nowhere.
        [Fact]
        public async Task AFormThatIsWrongComesBackAsTypedAndNothingIsSaved()
        {
            EnquiriesController controller = this.NewController();
            controller.ModelState.AddModelError("Form.Email", "Wrong.");
            var form = new ContactInputModel { Name = "Sam Taylor" };

            IActionResult result = await controller.Contact(form);

            ContactPageViewModel model = Assert.IsType<ContactPageViewModel>(Assert.IsType<ViewResult>(result).Model);
            Assert.Same(form, model.Form);
            Assert.Null(model.Problem);
            this.formGuard.Verify(x => x.CheckAsync(It.IsAny<HttpContext>(), It.IsAny<string>()), Times.Never);
            this.enquiries.Verify(x => x.CreateContactAsync(It.IsAny<ContactInputModel>()), Times.Never);
        }

        // A program is thanked like a person, so it learns nothing from the reply, and nothing
        // it sent is saved or emailed.
        [Fact]
        public async Task AProgramIsThankedAndNothingIsSaved()
        {
            this.GuardSays(FormGuardResult.Automated);
            EnquiriesController controller = this.NewController();

            IActionResult result = await controller.Contact(new ContactInputModel());

            AssertThanked(controller, result);
            this.enquiries.Verify(x => x.CreateContactAsync(It.IsAny<ContactInputModel>()), Times.Never);
        }

        // A person the "are you a person" check stopped gets the form back as typed, with the
        // reason at its top, and can send it again.
        [Fact]
        public async Task APersonTheCheckStoppedGetsTheFormBackWithTheReason()
        {
            this.GuardSays(FormGuardResult.ChallengeFailed);
            EnquiriesController controller = this.NewController();
            var form = new ContactInputModel { Name = "Sam Taylor" };

            IActionResult result = await controller.Contact(form);

            ContactPageViewModel model = Assert.IsType<ContactPageViewModel>(Assert.IsType<ViewResult>(result).Model);
            Assert.Same(form, model.Form);
            Assert.Equal(FormNames.ChallengeFailedMessage, model.Problem);
            this.enquiries.Verify(x => x.CreateContactAsync(It.IsAny<ContactInputModel>()), Times.Never);
        }

        // A form that is right is saved once and answered with a redirect, so a refresh of the
        // page that thanks sends nothing again.
        [Fact]
        public async Task AFormThatIsRightIsSavedAndAnsweredWithARedirect()
        {
            this.GuardSays(FormGuardResult.Passed);
            EnquiriesController controller = this.NewController();
            var form = new ContactInputModel { Name = "Sam Taylor" };

            IActionResult result = await controller.Contact(form);

            AssertThanked(controller, result);
            this.enquiries.Verify(x => x.CreateContactAsync(form), Times.Once);
            this.formGuard.Verify(x => x.CheckAsync(It.IsAny<HttpContext>(), FormNames.Contact), Times.Once);
        }

        // The thanks crosses the redirect and stands on the page in the place of the form.
        [Fact]
        public async Task ThePageAfterTheRedirectThanks()
        {
            EnquiriesController controller = this.NewController();
            controller.TempData["Sent:" + FormNames.Contact] = true;

            IActionResult result = await controller.Contact();

            ContactPageViewModel model = Assert.IsType<ContactPageViewModel>(Assert.IsType<ViewResult>(result).Model);
            Assert.True(model.Sent);
        }

        // The redirect goes to the page itself and opens it at the form, where the thanks
        // stands, and the thanks is waiting for it.
        private static void AssertThanked(EnquiriesController controller, IActionResult result)
        {
            RedirectToActionResult redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal(nameof(EnquiriesController.Contact), redirect.ActionName);
            Assert.Equal("form", redirect.Fragment);
            Assert.Equal(true, controller.TempData["Sent:" + FormNames.Contact]);
        }

        private void GuardSays(FormGuardResult result)
        {
            this.formGuard.Setup(x => x.CheckAsync(It.IsAny<HttpContext>(), It.IsAny<string>())).ReturnsAsync(result);
        }

        // The controller asks for addresses, the scheme of the request and the thanks carried
        // across a redirect, so it is given a request, an address helper that answers nothing
        // and a store for the thanks that keeps it in memory.
        private EnquiriesController NewController()
        {
            var httpContext = new DefaultHttpContext();

            return new EnquiriesController(this.enquiries.Object, this.contactPage.Object, this.formGuard.Object)
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                Url = Mock.Of<IUrlHelper>(),
                TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>()),
            };
        }
    }
}
