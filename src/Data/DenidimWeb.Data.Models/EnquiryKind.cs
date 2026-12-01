namespace DenidimWeb.Data.Models
{
    // Which of the site's forms an enquiry came through. The numbers are what the database
    // keeps, so a kind keeps its number for good and a new kind takes the next one.
    public enum EnquiryKind
    {
        // The general contact form.
        Contact = 1,

        // The request for a free homepage concept.
        HomepageConcept = 2,
    }
}
