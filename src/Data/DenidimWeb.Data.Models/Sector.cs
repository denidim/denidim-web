namespace DenidimWeb.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    // A kind of business the sites are made for, such as plumbers or shops, and the page
    // written for it.
    public class Sector : SitePage
    {
        public Sector()
        {
            this.Services = new HashSet<Service>();
            this.PortfolioProjects = new HashSet<PortfolioProject>();
        }

        // From here down, the blocks of the kind's own page. Each may stay empty, and an empty
        // one is left off the page. A kind with no lede has no page: its address answers "not
        // found". A list holds one point per line, and the parts of a point are parted by "|".
        //
        // Where a text names one of our prices it carries the mark {price}, and not the number:
        // the page writes there the price of the service the kind starts with.
        //
        // The lede: the lines under the main heading.
        [MaxLength(400)]
        public string Lede { get; set; }

        // The heading above the list, as in "What a tradesman's website has to do.".
        [MaxLength(100)]
        public string NeedsHeading { get; set; }

        // What a site for this kind of business has to do, one point per line: "title | text".
        [MaxLength(1500)]
        public string Needs { get; set; }

        // The service a firm of this kind usually starts with. Its price is the one the page's
        // head, its title and its description show. None leaves the price off.
        public int? StartServiceId { get; set; }

        public virtual Service StartService { get; set; }

        // The services that suit this kind of business. Its page links to each of them, and
        // each service's page links back.
        public virtual ICollection<Service> Services { get; set; }

        // The example sites shown under it.
        public virtual ICollection<PortfolioProject> PortfolioProjects { get; set; }
    }
}
