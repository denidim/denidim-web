namespace DenidimWeb.Web
{
    // The names of the cookies the site can set, each written once. They are the framework's own
    // names, left as it gives them. The cookies page lists them from here, and a test
    // (CookiesPageWebTests) fails when the site sets a cookie that the page does not name.
    public static class SiteCookies
    {
        // Remembers that the visitor has seen the cookie notice (the cookie policy's consent
        // cookie). site.js writes it when the notice's button is pressed.
        public const string Consent = ".AspNet.Consent";

        // Proves that a form was sent from our own page. The framework adds a code to the end of
        // the name, so this is how the name starts.
        public const string AntiforgeryStart = ".AspNetCore.Antiforgery";

        // Carries the "it's arrived" message to the page after a sent form, and goes once it is
        // shown.
        public const string TempData = ".AspNetCore.Mvc.CookieTempDataProvider";

        // Keeps us signed in while we manage the site. Visitors never get it.
        public const string SignIn = ".AspNetCore.Identity.Application";
    }
}
