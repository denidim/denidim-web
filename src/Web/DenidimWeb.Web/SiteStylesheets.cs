namespace DenidimWeb.Web
{
    /// <summary>
    /// The site's stylesheets, in the order they are combined into one file.
    /// </summary>
    /// <remarks>
    /// Order is the cascade: on equal specificity a later file overrides an earlier one, so a
    /// new stylesheet goes at the end of its group, not at the end of the list. A file under
    /// wwwroot/css that is not listed here is not loaded at all; a test checks none is left out.
    /// </remarks>
    public static class SiteStylesheets
    {
        /// <summary>
        /// The address the combined stylesheet is served at.
        /// </summary>
        public const string BundleRoute = "/css/site.min.css";

        /// <summary>
        /// Source files, relative to wwwroot.
        /// </summary>
        public static readonly string[] SourceFiles =
        {
            "/css/base/variables.css",
            "/css/base/fonts.css",
            "/css/base/base.css",

            "/css/components/environment-strip.css",
            "/css/components/cookie-notice.css",
            "/css/components/forms.css",
            "/css/components/buttons.css",
            "/css/components/header.css",
            "/css/components/footer.css",
            "/css/components/breadcrumbs.css",
            "/css/components/page-head.css",
            "/css/components/title-block.css",
            "/css/components/schedule.css",
            "/css/components/steps.css",
            "/css/components/cases.css",
            "/css/components/call.css",
            "/css/components/drawing.css",
            "/css/components/example-card.css",
            "/css/components/sector-links.css",
            "/css/components/faq.css",
            "/css/components/review-card.css",
            "/css/components/clauses.css",
            "/css/components/motion.css",

            "/css/pages/home.css",
            "/css/pages/service.css",
            "/css/pages/example.css",
            "/css/pages/sector.css",
            "/css/pages/contact.css",
            "/css/pages/concept.css",
            "/css/pages/about.css",
            "/css/pages/terms.css",
            "/css/pages/place.css",
        };
    }
}
