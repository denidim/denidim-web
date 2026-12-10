namespace DenidimWeb.Common
{
    // The limits of an enquiry and every message a person may read on its forms, written once.
    // The model in the database and the input model of each form take them from here, and the
    // browser gets the same ones through the data-val attributes the tag helpers write.
    public static class EnquiryRules
    {
        // Longer than any real answer, short enough that a form cannot carry a book.
        public const int NameMaxLength = 100;

        // The longest an email address can be.
        public const int EmailMaxLength = 254;

        public const int PhoneMaxLength = 30;

        public const int BusinessNameMaxLength = 150;

        public const int TradeMaxLength = 100;

        public const int CurrentWebsiteMaxLength = 300;

        public const int MessageMaxLength = 2000;

        // The word a choice of "How did you hear about us?" posts.
        public const int HeardAboutMaxLength = 40;

        // How long an enquiry is kept, counted from the day it arrived. /privacy promises it,
        // and the admin panel marks an enquiry that is older; the developer deletes it there by
        // hand, since only they know whether it became a job or was heard from again.
        public const int KeepMonths = 12;

        // At the top of the admin panel's list, after an enquiry was deleted there.
        public const string DeletedMessage = "The enquiry has been deleted for good.";

        public const string NameRequiredMessage = "Please tell us your name.";

        public const string NameShapeMessage = "Please use letters only. Spaces, hyphens and apostrophes are fine.";

        public const string EmailRequiredMessage = "Please give an email address we can reply to.";

        public const string EmailShapeMessage = "Please enter a full email address, for example name@example.com.";

        // Both example numbers are from the ranges Ofcom keeps for made-up numbers, so they are
        // nobody's.
        public const string PhoneShapeMessage = "Please enter a UK phone number, for example 07700 900123 or 020 7946 0958.";

        public const string BusinessNameRequiredMessage = "Please tell us what your business is called.";

        public const string TradeRequiredMessage = "Please say what your business does, and where.";

        public const string MessageRequiredMessage = "Please write your message.";

        public const string MessageLinksMessage = "Please write it in your own words. A message that is mostly web links cannot be sent.";

        public const string TooLongMessage = "That is too long. Please make it shorter.";
    }
}
