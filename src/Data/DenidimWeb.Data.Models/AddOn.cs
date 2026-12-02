namespace DenidimWeb.Data.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Data.Common.Models;

    // Something a customer can add to a service for a price of its own, such as card payment at
    // booking. It is a line on the pages of the services it goes with and in the price list, not
    // a page, so it has no address.
    public class AddOn : BaseDeletableModel<int>
    {
        public AddOn()
        {
            this.Services = new HashSet<Service>();
        }

        // The name the code knows the add-on by (AddOnCodes). Unique. An add-on made in the
        // admin panel has none.
        [MaxLength(40)]
        public string Code { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; }

        // In pounds.
        public decimal Price { get; set; }

        // The price is where the add-on starts ("from £600").
        public bool IsPriceFrom { get; set; }

        // What the price buys when that is not the whole add-on, as in "£60 for each 20".
        [MaxLength(60)]
        public string PriceNote { get; set; }

        // Lower comes first.
        public int DisplayOrder { get; set; }

        public bool IsVisible { get; set; }

        // The services it can be added to.
        public virtual ICollection<Service> Services { get; set; }
    }
}
