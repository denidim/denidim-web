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

        // The heading above the example, as in "How your customer uses it.". It is a text of
        // the service and not of the page, because who the example follows differs: the
        // customer's customer for a website, the owner for the monthly support.
        [MaxLength(100)]
        public string ExampleHeading { get; set; }

        // Whose day the example on the page follows, as in "an alloy wheel workshop".
        [MaxLength(100)]
        public string ExampleName { get; set; }

        // The steps of the example, one per line.
        [MaxLength(1500)]
        public string ExampleSteps { get; set; }

        // For a service that is a different job for every customer: a few jobs it could be,
        // one per line, "whose | what we build | about what it costs". Not the steps above,
        // which follow one example from its start to its end.
        //
        // The sums in the third part are estimates for a made-up job and are written as
        // numbers. Only where the first one starts is the service's own price, and carries
        // its mark.
        [MaxLength(1500)]
        public string Examples { get; set; }

        // How the service is sold, when that takes more than a price and a start: its steps
        // in order, one per line, "title | text".
        [MaxLength(1500)]
        public string Process { get; set; }

        // In pounds: what the written description of the work costs, for a service that is
        // sold by one. Null for a service that needs none. A text names it by its mark,
        // {description}.
        public decimal? DescriptionPrice { get; set; }

        // In pounds: what an hour of work outside the service costs, for a service that is
        // charged by the month and has such work. A text names it by its mark, {hour}.
        public decimal? HourPrice { get; set; }

        // "What is in it", one point per line: "title | text". A third part is the slug of the
        // service the point leads to. A line that starts with a label in square brackets,
        // "[Either] title | text", is a part of the point above it and is shown in a box of
        // its own under that point: one of a few to choose from ("Either", "Or"), or what is
        // done when ("Month 1", "Every month").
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
