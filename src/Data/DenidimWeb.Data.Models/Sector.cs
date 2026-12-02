namespace DenidimWeb.Data.Models
{
    using System.Collections.Generic;

    // A kind of business the sites are made for, such as plumbers or shops, and the page
    // written for it.
    public class Sector : SitePage
    {
        public Sector()
        {
            this.Services = new HashSet<Service>();
            this.PortfolioProjects = new HashSet<PortfolioProject>();
        }

        // The services that suit this kind of business. Its page links to each of them, and
        // each service's page links back.
        public virtual ICollection<Service> Services { get; set; }

        // The example sites shown under it.
        public virtual ICollection<PortfolioProject> PortfolioProjects { get; set; }
    }
}
