namespace DenidimWeb.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    // One of the services the business sells, and the page that describes it.
    public class Service : SitePage
    {
        public Service()
        {
            this.AddOns = new HashSet<AddOn>();
            this.Sectors = new HashSet<Sector>();
            this.PortfolioProjects = new HashSet<PortfolioProject>();
            this.Reviews = new HashSet<Review>();
            this.Faqs = new HashSet<Faq>();
        }

        public ServiceGroup Group { get; set; }

        // The line or two a list of services shows under the name: what the customer gets.
        // Not the description for search engines, which also names the price; a list shows
        // the price beside it.
        [Required]
        [MaxLength(300)]
        public string Summary { get; set; }

        // In pounds. For a service done every month, the price of one month.
        //
        // A number and not a ready text such as "from £750": every page writes a price the same
        // way, and what it costs to move from one service up to the next is worked out from the
        // two prices, not typed a second time.
        public decimal Price { get; set; }

        // The price is where the service starts ("from £750"), not what every customer pays.
        public bool IsPriceFrom { get; set; }

        // The level of monthly support that looks after what this service builds, once the
        // months in the price are over. None for a service that leaves nothing to look after.
        public int? SupportLevelId { get; set; }

        public virtual SupportLevel SupportLevel { get; set; }

        // What a customer can add to it for a price of its own.
        public virtual ICollection<AddOn> AddOns { get; set; }

        // The kinds of business it suits.
        public virtual ICollection<Sector> Sectors { get; set; }

        // The example sites that show it.
        public virtual ICollection<PortfolioProject> PortfolioProjects { get; set; }

        // The reviews from customers who bought it.
        public virtual ICollection<Review> Reviews { get; set; }

        // The questions customers ask about it.
        public virtual ICollection<Faq> Faqs { get; set; }
    }
}
