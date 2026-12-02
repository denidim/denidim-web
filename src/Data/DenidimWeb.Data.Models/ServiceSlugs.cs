namespace DenidimWeb.Data.Models
{
    // The services the code itself has to tell from the rest: the ones an add-on or a level of
    // support is tied to, the ones whose price a page names inside a sentence, the ones
    // another service's page leads to, and the ones whose page gets its first texts from the
    // seeding. A slug is the one thing about a service that never changes, so the code knows
    // a service by it and by nothing else.
    public static class ServiceSlugs
    {
        public const string Website = "small-business-website";

        public const string WebsiteWithBooking = "website-with-booking-and-quotes";

        public const string OnlineShop = "online-shop";

        public const string CustomSystem = "bespoke-booking-system";

        // "Business online". Its address uses the words people type into a search.
        public const string BusinessOnline = "google-business-profile-setup";

        public const string Support = "website-support";

        public const string LocalSeo = "local-seo";

        public const string SocialMedia = "social-media-management";
    }
}
