namespace DenidimWeb.Data.Models
{
    // The kinds of business the code itself has to tell from the rest: the ones the seeding
    // adds with the texts of their pages, and the ones an example site is shown under. A slug
    // is the one thing about a kind that never changes, so the code knows a kind by it and by
    // nothing else.
    public static class SectorSlugs
    {
        public const string Tradesmen = "tradesmen";

        public const string Plumbers = "plumbers";

        public const string Garages = "garages";

        public const string CarpetCleaners = "carpet-cleaners";

        public const string Salons = "salons";

        public const string Shops = "shops";

        public const string Artists = "artists";

        public const string Consultancies = "consultancies";
    }
}
