namespace DenidimWeb.Services.Data.Pages
{
    using DenidimWeb.Common;
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Pages;

    // The privacy page names no price and reads nothing from the database, so there is nothing
    // to wait for: its model is made at once.
    public class PrivacyPageService : IPrivacyPageService
    {
        public PrivacyPageViewModel Get()
        {
            return new PrivacyPageViewModel
            {
                MetaTitle = "Privacy",
                MetaDescription = "What Denidim Web Services does with the details you send through its forms: what we keep, why, who else handles it, for how long, and your rights under UK law.",
                EnquiryKeepMonths = EnquiryRules.KeepMonths,
                Call = new CallViewModel { Label = "Privacy" },
            };
        }
    }
}
