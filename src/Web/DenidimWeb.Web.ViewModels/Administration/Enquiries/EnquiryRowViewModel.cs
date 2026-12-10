namespace DenidimWeb.Web.ViewModels.Administration.Enquiries
{
    // One enquiry in the admin panel's list: when, which form, who, and its marks.
    public class EnquiryRowViewModel
    {
        public int Id { get; set; }

        // As a clock in the UK showed it when the enquiry arrived, ready to print.
        public string ArrivedOn { get; set; }

        // The same moment for the time element's datetime attribute.
        public string ArrivedOnMachine { get; set; }

        public string Form { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public bool EmailNotSent { get; set; }

        public bool IsOverKeepTime { get; set; }

        // A row with no mark leaves the place of the marks off, so that on a phone it leaves
        // no gap.
        public bool HasMarks => this.EmailNotSent || this.IsOverKeepTime;
    }
}
