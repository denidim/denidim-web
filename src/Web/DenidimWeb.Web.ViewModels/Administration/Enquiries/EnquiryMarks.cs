namespace DenidimWeb.Web.ViewModels.Administration.Enquiries
{
    // The two marks an enquiry can carry in the admin panel, in the words of a row of the list.
    // The dashboard names its figures with the same words, so they are written here once.
    public static class EnquiryMarks
    {
        // The email that tells the business about the enquiry did not go.
        public const string EmailNotSent = "Email not sent";

        // It arrived longer ago than /privacy says an enquiry is kept.
        public static string OverKeepTime(int months)
        {
            return "Over " + months + " months";
        }
    }
}
