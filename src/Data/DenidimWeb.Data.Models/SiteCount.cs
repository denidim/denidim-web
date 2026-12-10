namespace DenidimWeb.Data.Models
{
    using System;

    // How many times one thing happened on the site in one day: a visit, a form opened, the
    // phone number or the email address tapped. The dashboard adds the days up. A row is a sum
    // and nothing else: it holds no address, no browser and nothing that tells one visitor from
    // another. That is why it is not built on the base model with its dates, and why its key is
    // the day and the kind (SiteCountConfiguration), of which there can be only one row.
    public class SiteCount
    {
        // The business's day, not the server's: the server keeps UTC (UkTime).
        public DateOnly Day { get; set; }

        public SiteCountKind Kind { get; set; }

        public int Count { get; set; }
    }
}
