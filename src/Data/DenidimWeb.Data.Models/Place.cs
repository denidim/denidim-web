namespace DenidimWeb.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    // A county or a town the business works in, and the page written for it.
    //
    // Places are not kept in a tree: a county and a town stand side by side, as their addresses
    // do, so nothing has to say which town lies in which county.
    public class Place : SitePage
    {
        public Place()
        {
            this.PortfolioProjects = new HashSet<PortfolioProject>();
            this.Reviews = new HashSet<Review>();
        }

        // From here down, the blocks of the place's own page. Each may stay empty, and an empty
        // one is left off the page. A place with no lede has no page: its address answers "not
        // found". A list holds one point per line, and the parts of a point are parted by "|".
        //
        // Where a text names one of our prices it carries the mark {price}, and not the number:
        // the page writes there the price of the service the place starts with.
        //
        // The lede: the lines under the main heading.
        [MaxLength(400)]
        public string Lede { get; set; }

        // The heading above the local points, as in "Built for Surrey businesses, proven here.".
        [MaxLength(100)]
        public string LocalHeading { get; set; }

        // What makes our work fit this place, one point per line: "title | text".
        [MaxLength(1500)]
        public string LocalPoints { get; set; }

        // The service a firm here usually starts with. Its price is the one the page's head,
        // its title and its description show. None leaves the price off.
        public int? StartServiceId { get; set; }

        public virtual Service StartService { get; set; }

        // The example sites built for firms here.
        public virtual ICollection<PortfolioProject> PortfolioProjects { get; set; }

        // The reviews from customers here.
        public virtual ICollection<Review> Reviews { get; set; }
    }
}
