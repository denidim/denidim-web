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

        // From here down, the blocks of the service's own page. Each may stay empty, and an
        // empty one is left off the page. A service with no lede has no page yet. A list holds
        // one point per line, and the parts of a point are parted by "|".
        //
        // Where a text names one of our prices it carries a mark, such as {price}, and not the
        // number: the page writes the price there (PriceMarks in the services).
        //
        // The lede: the lines under the main heading.
        [MaxLength(400)]
        public string Lede { get; set; }

        // The facts in the strip under the first screen, one per line:
        // "label | the fact | a line under it".
        [MaxLength(1000)]
        public string Facts { get; set; }

        // Whose day the example on the page follows, as in "an alloy wheel workshop".
        [MaxLength(100)]
        public string ExampleName { get; set; }

        // The steps of the example, one per line.
        [MaxLength(1500)]
        public string ExampleSteps { get; set; }

        // "What is in it", one point per line: "title | text". A third part is the slug of the
        // service the point leads to. A line that starts with a label in square brackets,
        // "[Either] title | text", is one of a few to choose from under the point above it.
        [MaxLength(3000)]
        public string Included { get; set; }

        // What else is not in the price, in a sentence. What can be added for a price of its
        // own is not written here: the page lists the add-ons from their own table.
        [MaxLength(500)]
        public string NotIncluded { get; set; }

        // The line under the ladder: what moving up to this service costs.
        [MaxLength(300)]
        public string LadderNote { get; set; }

        // The ladder: the service a customer moves up from to reach this one, and the one they
        // can move up to from it. Kept as two links and not worked out from the order of the
        // services, because the ladder has a branch: the website with booking and the online
        // shop both stand on the website, and both lead to the custom system.
        public int? StepBeforeId { get; set; }

        public virtual Service StepBefore { get; set; }

        public int? StepAfterId { get; set; }

        public virtual Service StepAfter { get; set; }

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
