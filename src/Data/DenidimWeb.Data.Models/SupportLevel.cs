namespace DenidimWeb.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Data.Common.Models;

    // One level of the monthly support: what a month costs for a site of a given size. It is a
    // price on the pages of the services it looks after and in the price list, not a page, so
    // it has no address.
    public class SupportLevel : BaseDeletableModel<int>
    {
        public SupportLevel()
        {
            this.Services = new HashSet<Service>();
        }

        // The name the code knows the level by (SupportLevelCodes). Unique. A level made in the
        // admin panel has none.
        [MaxLength(40)]
        public string Code { get; set; }

        // What the level is for, as in "A small website".
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        // What a month of the level covers, in a sentence or two. The page of the monthly
        // support shows it under the level's name. A level with no text is shown with its
        // name and its price alone.
        [MaxLength(500)]
        public string Includes { get; set; }

        // In pounds, for one month.
        public decimal Price { get; set; }

        // The price is where the level starts ("from £150").
        public bool IsPriceFrom { get; set; }

        // Lower comes first.
        public int DisplayOrder { get; set; }

        // The services whose sites it looks after.
        public virtual ICollection<Service> Services { get; set; }
    }
}
