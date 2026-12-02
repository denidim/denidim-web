namespace DenidimWeb.Common
{
    public static class GlobalConstants
    {
        // The business's name, as the pages, the page titles and the emails write it.
        public const string SystemName = "Denidim Web Services";

        // The name in short, for where the full one has no room: the end of a long page title.
        public const string ShortName = "Denidim Web";

        // The live site's address, with no slash at the end. For what has to name the live site
        // whichever copy of the code is running.
        public const string SiteUrl = "https://denidimweb.co.uk";

        // Where a visitor writes to. Named once, so the pages, the forms and the emails never
        // show two different addresses.
        public const string ContactEmail = "work@denidimweb.co.uk";

        // The phone number as a page shows it, and as a link dials it. This one is from the
        // range Ofcom keeps for drama and rings no one: the business's own number takes its
        // place before the site goes live.
        public const string ContactPhoneText = "01632 960 123";

        public const string ContactPhoneNumber = "+441632960123";

        public const string AdministratorRoleName = "Administrator";

        // The shortest password an account may be given.
        public const int PasswordMinimumLength = 10;
    }
}
