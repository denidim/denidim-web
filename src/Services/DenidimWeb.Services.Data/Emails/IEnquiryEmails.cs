namespace DenidimWeb.Services.Data.Emails
{
    using System.Threading.Tasks;

    using DenidimWeb.Data.Models;

    // The two emails a sent form brings, in the words of the form it came from. Each answers
    // whether the email went, and neither throws: the enquiry is saved before either is sent,
    // and what is kept when one did not go is decided by EnquiriesService.
    public interface IEnquiryEmails
    {
        // To the business, with everything the visitor typed. Pressing Reply answers the visitor.
        Task<bool> NoticeToTheBusinessAsync(Enquiry enquiry);

        // To the address the visitor gave, so that they know it arrived.
        Task<bool> AcknowledgementToTheSenderAsync(Enquiry enquiry);
    }
}
