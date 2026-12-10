namespace DenidimWeb.Services.Data.Pages
{
    using DenidimWeb.Web.ViewModels.Pages;

    public interface ICookiesPageService
    {
        // visitsAreCounted: whether the browser that asks is counted, for the switch of the
        // clause on counting visits.
        CookiesPageViewModel Get(bool visitsAreCounted);
    }
}
