namespace DenidimWeb.Data.Models
{
    // The questions the code adds itself (FaqsSeeder), each by a code that names it. A question
    // has no address, and its wording can be changed in the admin panel, so the code is the one
    // thing about it that never changes. The admin panel neither shows a code nor changes it,
    // and a question added there has none.
    public static class FaqCodes
    {
        public const string FreeConcept = "free-concept";

        public const string OwnSite = "own-site";

        public const string PaymentPlans = "payment-plans";

        public const string DomainAndEmail = "domain-and-email";

        public const string MoveUp = "move-up";

        public const string AfterTwoMonths = "after-two-months";

        public const string WhoWritesText = "who-writes-text";

        public const string OutsideSurrey = "outside-surrey";

        public const string WebsiteTimeline = "website-timeline";

        public const string WebsiteExtraPages = "website-extra-pages";

        public const string BookingDouble = "booking-double";

        public const string BookingPayments = "booking-payments";

        public const string ShopProducts = "shop-products";

        public const string ShopFees = "shop-fees";

        public const string SystemSpec = "system-spec";

        public const string BusinessOnlineCredit = "business-online-credit";

        public const string SupportSmallChange = "support-small-change";

        public const string SeoSixMonths = "seo-six-months";

        public const string SocialGroups = "social-groups";
    }
}
