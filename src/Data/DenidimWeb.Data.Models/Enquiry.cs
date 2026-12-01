namespace DenidimWeb.Data.Models
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Data.Common.Models;

    // A message a visitor sent through one of the site's forms; Kind says which form.
    //
    // CreatedOn, from the base model, is the moment it arrived, and the time an enquiry may be
    // kept is counted from it. There is no "deleted" mark on purpose: an enquiry holds a
    // person's details, so one that is deleted has to be gone, not hidden.
    public class Enquiry : BaseModel<int>
    {
        public EnquiryKind Kind { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(254)]
        public string Email { get; set; }

        [MaxLength(30)]
        public string Phone { get; set; }

        [MaxLength(150)]
        public string BusinessName { get; set; }

        // What the business does, in the visitor's own words.
        [MaxLength(100)]
        public string Sector { get; set; }

        // The site the business has now, if it has one.
        [MaxLength(300)]
        public string CurrentWebsite { get; set; }

        [MaxLength(4000)]
        public string Message { get; set; }
    }
}
