namespace DenidimWeb.Data.Models
{
    // The two groups the services are sold in. The numbers are what the database keeps, so a
    // group keeps its number for good.
    public enum ServiceGroup
    {
        // Built once, for a one-off price.
        Built = 1,

        // Done every month, for a price a month.
        Monthly = 2,
    }
}
