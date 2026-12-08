namespace DenidimWeb.Web.ViewModels.Enquiries
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Web.ViewModels.Validation;

    using static DenidimWeb.Common.EnquiryRules;

    // What a visitor types into the form that asks for a free homepage concept, and nothing
    // else, in the order the form asks it. The first three are the three short questions about
    // the firm. The limits and the messages are the enquiry's (EnquiryRules).
    public class ConceptInputModel
    {
        [Required(ErrorMessage = BusinessNameRequiredMessage)]
        [MaxLength(BusinessNameMaxLength, ErrorMessage = TooLongMessage)]
        public string BusinessName { get; set; }

        [Required(ErrorMessage = TradeRequiredMessage)]
        [MaxLength(TradeMaxLength, ErrorMessage = TooLongMessage)]
        public string Trade { get; set; }

        // No shape is asked of it: people give a bare name, "www..." or a Facebook page.
        [MaxLength(CurrentWebsiteMaxLength, ErrorMessage = TooLongMessage)]
        public string CurrentWebsite { get; set; }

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

        [MaxLength(MessageMaxLength, ErrorMessage = TooLongMessage)]
        [NotMostlyLinks(ErrorMessage = MessageLinksMessage)]
        public string Message { get; set; }

        // As on the contact form (ContactInputModel).
        [MaxLength(HeardAboutMaxLength, ErrorMessage = TooLongMessage)]
        public string HeardAbout { get; set; }
    }
}
