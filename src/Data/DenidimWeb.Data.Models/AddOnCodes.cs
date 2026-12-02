namespace DenidimWeb.Data.Models
{
    // The add-ons the code adds itself (AddOnsSeeder), each by a code that names it. An add-on
    // has no address, and its name can be changed in the admin panel, so the code is the one
    // thing about it that never changes. The admin panel neither shows a code nor changes it,
    // and an add-on made there has none.
    public static class AddOnCodes
    {
        public const string ExtraPage = "extra-page";

        public const string CardPayment = "card-payment";

        public const string Invoices = "invoices";

        public const string StaffCalendars = "staff-calendars";

        public const string Reminder = "reminder";

        public const string CustomerAccounts = "customer-accounts";

        public const string ProductVariants = "product-variants";

        public const string DiscountCodes = "discount-codes";

        public const string DeliveryByWeight = "delivery-by-weight";

        public const string MoreProducts = "more-products";

        public const string ProgramLink = "program-link";
    }
}
