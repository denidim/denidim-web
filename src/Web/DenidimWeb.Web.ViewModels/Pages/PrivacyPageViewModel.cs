namespace DenidimWeb.Web.ViewModels.Pages
{
    public class PrivacyPageViewModel
    {
        public string MetaTitle { get; set; }

        public string MetaDescription { get; set; }

        // How long an enquiry is kept, from the number the admin panel marks enquiries by, so
        // that the page and the panel cannot disagree.
        public int EnquiryKeepMonths { get; set; }

        public CallViewModel Call { get; set; }
    }
}
