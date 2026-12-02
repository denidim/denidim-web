namespace DenidimWeb.Web.ViewModels.Services
{
    // One level of the monthly support as its page shows it: what the level is for, what a
    // month of it covers and what a month costs.
    public class SupportLevelViewModel
    {
        public string Name { get; set; }

        // Null for a level that has no text: it is shown with its name and its price alone.
        public string Includes { get; set; }

        // The price as the page writes it: "£35" or "from £150".
        public string Price { get; set; }

        // What stands after the price: "a month".
        public string PricePeriod { get; set; }
    }
}
