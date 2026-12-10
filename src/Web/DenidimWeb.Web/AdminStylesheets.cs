namespace DenidimWeb.Web
{
    /// <summary>
    /// The admin panel's stylesheets, in the order they are combined into one file.
    /// </summary>
    /// <remarks>
    /// A bundle of its own, apart from <see cref="SiteStylesheets"/>, so that no visitor of the
    /// public pages downloads the panel's styles. It takes the site's ground (the variables, the
    /// fonts, the base), its forms and buttons, and the files under wwwroot/css/admin. A test
    /// checks that every file under wwwroot/css is in one of the two lists, and that none of the
    /// panel's is in the public one.
    /// </remarks>
    public static class AdminStylesheets
    {
        /// <summary>
        /// The address the combined stylesheet is served at.
        /// </summary>
        public const string BundleRoute = "/css/admin.min.css";

        /// <summary>
        /// Source files, relative to wwwroot.
        /// </summary>
        public static readonly string[] SourceFiles =
        {
            "/css/base/variables.css",
            "/css/base/fonts.css",
            "/css/base/base.css",

            "/css/components/environment-strip.css",
            "/css/components/forms.css",
            "/css/components/buttons.css",

            "/css/admin/frame.css",
            "/css/admin/list.css",
            "/css/admin/form.css",
            "/css/admin/door.css",
            "/css/admin/account.css",
            "/css/admin/dashboard.css",
            "/css/admin/enquiries.css",
            "/css/admin/reviews.css",
        };
    }
}
