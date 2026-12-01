namespace DenidimWeb.Data.Models
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Data.Common.Models;

    // One website shown in the portfolio: a screen of it on a computer and on a phone, grouped
    // by the kind of business it is for.
    public class PortfolioProject : BaseDeletableModel<int>
    {
        [Required]
        [MaxLength(120)]
        public string Title { get; set; }

        // The kind of business, as the filter above the portfolio names it.
        [Required]
        [MaxLength(60)]
        public string Sector { get; set; }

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

        // Lower comes first.
        public int DisplayOrder { get; set; }

        public bool IsVisible { get; set; }
    }
}
