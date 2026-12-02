namespace DenidimWeb.Services.Data
{
    using System.Globalization;

    // How a price is written on a page. Everything that shows a price asks here, so no page
    // writes "£2500" where another writes "£2,500".
    public static class PriceText
    {
        // What stands after the price of a service that is done every month.
        public const string AMonth = "a month";

        // "£2,500" for whole pounds, "£283.33" when there are pence. The comma and the point
        // are set here and not left to the language of the machine the site runs on.
        public static string Pounds(decimal amount)
        {
            string format = amount == decimal.Truncate(amount) ? "#,##0" : "#,##0.00";

            return "£" + amount.ToString(format, CultureInfo.InvariantCulture);
        }

        // The price a service starts at: "from £750".
        public static string From(decimal amount)
        {
            return "from " + Pounds(amount);
        }

        // A price as its row keeps it: the amount, and whether that is only where it starts.
        public static string Of(decimal amount, bool isFrom)
        {
            return isFrom ? From(amount) : Pounds(amount);
        }

        // A price with what it buys written after it, "£60 for each 20", for a price that is
        // not for the whole thing. With no note it is the price alone.
        public static string Of(decimal amount, bool isFrom, string note)
        {
            string price = Of(amount, isFrom);

            return string.IsNullOrEmpty(note) ? price : price + " " + note;
        }
    }
}
