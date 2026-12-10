namespace DenidimWeb.Services.Data.Tests
{
    using DenidimWeb.Common;
    using DenidimWeb.Services.Data.Pages;
    using DenidimWeb.Web.ViewModels.Pages;

    using Xunit;

    public class PrivacyPageServiceTests
    {
        [Fact]
        public void TheModelCarriesItsMetaDataAndTheCall()
        {
            PrivacyPageViewModel model = new PrivacyPageService().Get();

            Assert.Equal("Privacy", model.MetaTitle);
            Assert.InRange(model.MetaDescription.Length, 100, 170);
            Assert.Equal(EnquiryRules.KeepMonths, model.EnquiryKeepMonths);
            Assert.Equal("Privacy", model.Call.Label);
        }
    }
}
