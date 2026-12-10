namespace DenidimWeb.Web.ViewModels.Administration.Enquiries
{
    using System.Collections.Generic;

    // The admin panel's list of enquiries, the newest first.
    public class EnquiryListViewModel
    {
        // The line under the heading: how many there are, or that there are none.
        public string Summary { get; set; }

        // How long an enquiry is kept, for the words of its mark.
        public int KeepMonths { get; set; }

        public IReadOnlyList<EnquiryRowViewModel> Rows { get; set; }

        // A line carried across the redirect after an enquiry was deleted. Empty otherwise.
        public string Notice { get; set; }
    }
}
