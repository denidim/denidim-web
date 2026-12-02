namespace DenidimWeb.Data.Models
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Data.Common.Models;

    // What every page kept in the database has, whatever it is about: a service, a kind of
    // business, a place or an example site. The four are written once, here, so the list of
    // pages a search engine is given and the forms that edit a page can treat them all alike.
    //
    // The text of a page's own blocks is not here. Each kind of page adds what it shows.
    public abstract class SitePage : BaseDeletableModel<int>
    {
        // What a slug may be: lower case letters and digits, in words joined by one hyphen.
        public const string SlugPattern = "^[a-z0-9]+(-[a-z0-9]+)*$";

        // The last part of the page's address, as in /services/online-shop. It never changes
        // once the page is public: other sites and search engines keep the address.
        [Required]
        [MaxLength(100)]
        [RegularExpression(SlugPattern)]
        public string Slug { get; set; }

        // The short name a link to the page carries, in the menu, the footer and a card.
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        // The title in the browser's tab and the blue line of a search result.
        [Required]
        [MaxLength(120)]
        public string MetaTitle { get; set; }

        // The lines a search engine may show under the title.
        [Required]
        [MaxLength(300)]
        public string MetaDescription { get; set; }

        // The one main heading at the top of the page.
        [Required]
        [MaxLength(150)]
        public string Heading { get; set; }

        // Lower comes first.
        public int DisplayOrder { get; set; }

        // A page that is not visible is not linked, not listed and answers "not found".
        public bool IsVisible { get; set; }
    }
}
