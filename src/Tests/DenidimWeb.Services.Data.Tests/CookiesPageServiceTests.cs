namespace DenidimWeb.Services.Data.Tests
{
    using DenidimWeb.Services.Data.Pages;
    using DenidimWeb.Web.ViewModels.Pages;

    using Xunit;

    public class CookiesPageServiceTests
    {
        [Fact]
        public void TheModelCarriesItsMetaDataAndTheCall()
        {
            CookiesPageViewModel model = new CookiesPageService().Get();

            Assert.Equal("Cookies", model.MetaTitle);
            Assert.InRange(model.MetaDescription.Length, 100, 170);
            Assert.Equal("Cookies", model.Call.Label);
        }
    }
}
