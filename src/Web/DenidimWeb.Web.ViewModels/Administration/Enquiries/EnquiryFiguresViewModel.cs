namespace DenidimWeb.Web.ViewModels.Administration.Enquiries
{
    // The enquiries' three figures on the dashboard: how many there are, and how many carry
    // each mark.
    public class EnquiryFiguresViewModel
    {
        public int All { get; set; }

        public int EmailNotSent { get; set; }

        public int OverKeepTime { get; set; }

        // How long an enquiry is kept, for the words of its figure.
        public int KeepMonths { get; set; }

        // A mark's figure stands out only when there is something to do about it.
        public bool EmailNotSentIsDue => this.EmailNotSent > 0;

        public bool OverKeepTimeIsDue => this.OverKeepTime > 0;
    }
}
