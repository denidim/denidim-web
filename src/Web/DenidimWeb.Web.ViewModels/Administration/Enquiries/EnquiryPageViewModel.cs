namespace DenidimWeb.Web.ViewModels.Administration.Enquiries
{
    // One enquiry with everything that was typed, as the admin panel shows it. A field the form
    // did not ask for, or the visitor left empty, is null and its line is left off the page.
    public class EnquiryPageViewModel
    {
        public int Id { get; set; }

        // As a clock in the UK showed it when the enquiry arrived, ready to print.
        public string ArrivedOn { get; set; }

        // The same moment for the time element's datetime attribute.
        public string ArrivedOnMachine { get; set; }

        public string Form { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        // The phone number as a tel: link dials it: digits, and a plus sign in front if it was
        // typed with one.
        public string PhoneLink { get; set; }

        public string BusinessName { get; set; }

        public string Trade { get; set; }

        // Shown as text, not as a link: a visitor can type anything into the box.
        public string CurrentWebsite { get; set; }

        public string Message { get; set; }

        public string HeardAbout { get; set; }

        // Whether the email about the enquiry went, and when, in UK time: "Sent 10 Dec 2026,
        // 09:43" or "Not sent".
        public string EmailToInbox { get; set; }

        public bool EmailNotSent { get; set; }

        public bool IsOverKeepTime { get; set; }

        // How long an enquiry is kept, for the words of its mark.
        public int KeepMonths { get; set; }
    }
}
