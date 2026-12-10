namespace DenidimWeb.Services.Data.Pages
{
    using DenidimWeb.Web.ViewModels;
    using DenidimWeb.Web.ViewModels.Pages;

    // The cookies page names no price and reads nothing from the database, so there is nothing
    // to wait for: its model is made at once. The cookies themselves are listed in its view,
    // each by its name in SiteCookies.
    public class CookiesPageService : ICookiesPageService
    {
        public CookiesPageViewModel Get(bool visitsAreCounted)
        {
            return new CookiesPageViewModel
            {
                MetaTitle = "Cookies",
                MetaDescription = "The few cookies the Denidim Web Services website sets, what each one does and how long it stays. No advertising or analytics cookies.",
                VisitsAreCounted = visitsAreCounted,
                Call = new CallViewModel { Label = "Cookies" },
            };
        }
    }
}
