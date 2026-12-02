namespace DenidimWeb.Data.Models
{
    using System.Collections.Generic;

    // A county or a town the business works in, and the page written for it.
    //
    // Places are not kept in a tree: a county and a town stand side by side, as their addresses
    // do, so nothing has to say which town lies in which county.
    public class Place : SitePage
    {
        public Place()
        {
            this.PortfolioProjects = new HashSet<PortfolioProject>();
        }

        // The example sites built for firms here.
        public virtual ICollection<PortfolioProject> PortfolioProjects { get; set; }
    }
}
