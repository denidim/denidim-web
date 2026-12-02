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
        }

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

        // A design made to show what a site for this kind of business could be, not a site built
        // for a customer. The page says so beside it.
        public bool IsConceptDemo { get; set; }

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

        // What its owner said about the work.
        public virtual ICollection<Review> Reviews { get; set; }
    }
}
