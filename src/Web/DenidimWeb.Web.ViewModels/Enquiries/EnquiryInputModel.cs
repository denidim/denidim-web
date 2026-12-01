namespace DenidimWeb.Web.ViewModels.Enquiries
{
    using System.ComponentModel.DataAnnotations;

    // What a visitor fills in on one of the site's forms. The lengths are the same as the
    // columns of the Enquiry model, so nothing a form lets through is cut short when it is saved.
    public class EnquiryInputModel
    {
        [Required(ErrorMessage = "Please tell us your name.")]
        [StringLength(100, ErrorMessage = "Please keep your name under {1} characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please give an email address we can reply to.")]
        [EmailAddress(ErrorMessage = "That email address does not look right. Please check it.")]
        [StringLength(254, ErrorMessage = "Please keep the email address under {1} characters.")]
        public string Email { get; set; }

        [StringLength(30, ErrorMessage = "Please keep the phone number under {1} characters.")]
        public string Phone { get; set; }

        [Display(Name = "Business name")]
        [StringLength(150, ErrorMessage = "Please keep the business name under {1} characters.")]
        public string BusinessName { get; set; }

        [Display(Name = "What your business does")]
        [StringLength(100, ErrorMessage = "Please keep this under {1} characters.")]
        public string Sector { get; set; }

        [Display(Name = "Your current website")]
        [StringLength(300, ErrorMessage = "Please keep the website address under {1} characters.")]
        public string CurrentWebsite { get; set; }

        [StringLength(4000, ErrorMessage = "Please keep your message under {1} characters.")]
        public string Message { get; set; }
    }
}
