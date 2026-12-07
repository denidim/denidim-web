namespace DenidimWeb.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    // One website shown as an example of the work, and the page that describes it: a screen of
    // it on a computer and on a phone, the services it is an example of and the kinds of
    // business it is shown under.
    public class PortfolioProject : SitePage
    {
        public PortfolioProject()
        {
            this.Services = new HashSet<Service>();
            this.Sectors = new HashSet<Sector>();
            this.Reviews = new HashSet<Review>();
            this.AddOns = new HashSet<PortfolioProjectAddOn>();
        }

        // The line on its card: what the site is, in a sentence.
        [MaxLength(300)]
        public string Summary { get; set; }

        // The live address of the site, if it can be visited.
        [MaxLength(300)]
        public string Url { get; set; }

        // The two pictures, as paths under wwwroot.
        [Required]
        [MaxLength(300)]
        public string DesktopImagePath { get; set; }

        [Required]
        [MaxLength(300)]
        public string MobileImagePath { get; set; }

        // A site invented to show what a site for this kind of business could be, not one built
        // for a customer. The page labels it "Example", the word the demo sites use of
        // themselves.
        public bool IsExample { get; set; }

        // From here down, the blocks of the example's own page. Each may stay empty, and an
        // empty one is left off the page. A list holds one point per line, and the parts of a
        // point are parted by "|".
        //
        // The lede: the lines under the main heading.
        [MaxLength(400)]
        public string Lede { get; set; }

        // What to try first once the site is open, in a sentence or two. A working firm's site
        // has none: nobody is asked to send it a booking.
        [MaxLength(300)]
        public string TryThis { get; set; }

        // What the site does, one point per line: "title | text".
        [MaxLength(1500)]
        public string Does { get; set; }

        // What a customer's own site like it would have that the example does not, one point
        // per line: "title | text". A site built for a customer has none.
        [MaxLength(1500)]
        public string WhenYours { get; set; }

        // The sentence that says what a site like this one costs. It names the sum by the mark
        // {price}, never as a number: the page writes there the price of the service it shows,
        // with its add-ons added.
        [MaxLength(300)]
        public string PriceNote { get; set; }

        // Where the firm the site was built for is, when that is one of the places the site has
        // a page for. That page then shows the site.
        public int? PlaceId { get; set; }

        public virtual Place Place { get; set; }

        // The services it is an example of. Most sites show one service; a large one can show
        // several.
        public virtual ICollection<Service> Services { get; set; }

        // The kinds of business it is shown under. One site can stand under several: a
        // plumber's site is an example for plumbers and for trades as a whole.
        public virtual ICollection<Sector> Sectors { get; set; }

        // The add-ons it shows on top of its service, each with how many times. A site like it
        // costs the service and these.
        public virtual ICollection<PortfolioProjectAddOn> AddOns { get; set; }

        // What its owner said about the work.
        public virtual ICollection<Review> Reviews { get; set; }
    }
}
