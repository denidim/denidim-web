namespace DenidimWeb.Web.ViewModels.Enquiries
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Web.ViewModels.Validation;

    using static DenidimWeb.Common.EnquiryRules;

    // What a visitor types into the contact form, and nothing else. The limits and the messages
    // are the enquiry's (EnquiryRules), so nothing the form lets through is refused when it is
    // saved.
    public class ContactInputModel
    {
        [Required(ErrorMessage = NameRequiredMessage)]
        [MaxLength(NameMaxLength, ErrorMessage = TooLongMessage)]
        [PersonName(ErrorMessage = NameShapeMessage)]
        public string Name { get; set; }

        [Required(ErrorMessage = EmailRequiredMessage)]
        [MaxLength(EmailMaxLength, ErrorMessage = TooLongMessage)]
        [StrictEmail(ErrorMessage = EmailShapeMessage)]
        public string Email { get; set; }

        [MaxLength(PhoneMaxLength, ErrorMessage = TooLongMessage)]
        [UkPhone(ErrorMessage = PhoneShapeMessage)]
        public string Phone { get; set; }

        [Required(ErrorMessage = MessageRequiredMessage)]
        [MaxLength(MessageMaxLength, ErrorMessage = TooLongMessage)]
        [NotMostlyLinks(ErrorMessage = MessageLinksMessage)]
        public string Message { get; set; }

        // The word of the answer the visitor chose, or empty. A word, not a number: a number
        // the framework could not read would get a message of the framework's own. The service
        // reads it, and a word that is not on the list counts as "not said".
        [MaxLength(HeardAboutMaxLength, ErrorMessage = TooLongMessage)]
        public string HeardAbout { get; set; }
    }
}
