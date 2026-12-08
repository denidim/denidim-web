namespace DenidimWeb.Data.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Common.Models;

    // A message a visitor sent through one of the site's forms; Kind says which form. The limits
    // are the forms' own (EnquiryRules), and the rules on the values are checks in the database
    // (EnquiryConfiguration).
    //
    // CreatedOn, from the base model, is the moment it arrived, and the time an enquiry may be
    // kept is counted from it. There is no "deleted" mark on purpose: an enquiry holds a
    // person's details, so one that is deleted has to be gone, not hidden.
    public class Enquiry : BaseModel<int>
    {
        public EnquiryKind Kind { get; set; }

        [Required]
        [MaxLength(EnquiryRules.NameMaxLength)]
        public string Name { get; set; }

        [Required]
        [MaxLength(EnquiryRules.EmailMaxLength)]
        public string Email { get; set; }

        [MaxLength(EnquiryRules.PhoneMaxLength)]
        public string Phone { get; set; }

        [MaxLength(EnquiryRules.BusinessNameMaxLength)]
        public string BusinessName { get; set; }

        // What the business does, and where, in the visitor's own words.
        [MaxLength(EnquiryRules.TradeMaxLength)]
        public string Trade { get; set; }

        // The site the business has now, if it has one.
        [MaxLength(EnquiryRules.CurrentWebsiteMaxLength)]
        public string CurrentWebsite { get; set; }

        [MaxLength(EnquiryRules.MessageMaxLength)]
        public string Message { get; set; }

        public HeardAbout HeardAbout { get; set; }

        // When the email that tells the business about the enquiry went. Empty: it did not go,
        // and the enquiry is still to be answered from the database.
        public DateTime? NoticeSentOn { get; set; }
    }
}
