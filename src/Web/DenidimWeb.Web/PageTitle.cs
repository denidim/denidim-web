namespace DenidimWeb.Web
{
    using DenidimWeb.Common;

    // The title a public page shows in the tab, as the blue line in Google and on a share card.
    // Google names the site itself on the row above a result, so a page may end its title with
    // what the visitor can do there instead of the business's name a second time. A page names
    // its own ending through SetPageMeta. One that names none keeps the business's name: the
    // legal pages and the pages Google never shows (not found, the login).
    public static class PageTitle
    {
        // The title stands as it is: it already says what the page offers (the home page).
        public const string NoEnding = "";

        private const string Separator = " - ";

        public static string Full(string title, string ending)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return GlobalConstants.SystemName;
            }

            ending ??= GlobalConstants.SystemName;
            return ending.Length == 0 ? title : title + Separator + ending;
        }
    }
}
