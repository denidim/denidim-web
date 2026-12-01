namespace DenidimWeb.Common
{
    public static class GlobalConstants
    {
        // The business's name, as the pages, the page titles and the emails write it.
        public const string SystemName = "Denidim Web Services";

        // The live site's address, with no slash at the end. For what has to name the live site
        // whichever copy of the code is running.
        public const string SiteUrl = "https://denidimweb.co.uk";

        public const string AdministratorRoleName = "Administrator";

        // The shortest password an account may be given.
        public const int PasswordMinimumLength = 10;
    }
}
