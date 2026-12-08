namespace DenidimWeb.Services.Data.Enquiries
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Emails;
    using DenidimWeb.Web.ViewModels.Enquiries;

    using Microsoft.EntityFrameworkCore;

    public class EnquiriesService : IEnquiriesService
    {
        // How long the same enquiry sent again counts as the first one sent twice.
        private static readonly TimeSpan ResentWindow = TimeSpan.FromMinutes(10);

        private readonly IRepository<Enquiry> enquiries;
        private readonly IEnquiryEmails emails;

        public EnquiriesService(IRepository<Enquiry> enquiries, IEnquiryEmails emails)
        {
            this.enquiries = enquiries;
            this.emails = emails;
        }

        public Task<int> CreateContactAsync(ContactInputModel input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            return this.SaveAsync(new Enquiry
            {
                Kind = EnquiryKind.Contact,
                Name = input.Name,
                Email = input.Email,
                Phone = input.Phone,
                Message = input.Message,
                HeardAbout = HeardAboutAnswers.Read(input.HeardAbout),
            });
        }

        public Task<int> CreateConceptAsync(ConceptInputModel input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            return this.SaveAsync(new Enquiry
            {
                Kind = EnquiryKind.HomepageConcept,
                BusinessName = input.BusinessName,
                Trade = input.Trade,
                CurrentWebsite = input.CurrentWebsite,
                Name = input.Name,
                Email = input.Email,
                Phone = input.Phone,
                Message = input.Message,
                HeardAbout = HeardAboutAnswers.Read(input.HeardAbout),
            });
        }

        // A field left empty, or filled with spaces only, is kept as "nothing", never as an
        // empty text: the two would otherwise have to be told apart everywhere the value is read.
        private static string Clean(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        // The one path both forms are saved through, so an enquiry is cleaned, saved and emailed
        // the same way whichever form it came from.
        private async Task<int> SaveAsync(Enquiry enquiry)
        {
            enquiry.Name = Clean(enquiry.Name);
            enquiry.Email = Clean(enquiry.Email);
            enquiry.Phone = Clean(enquiry.Phone);
            enquiry.BusinessName = Clean(enquiry.BusinessName);
            enquiry.Trade = Clean(enquiry.Trade);
            enquiry.CurrentWebsite = Clean(enquiry.CurrentWebsite);
            enquiry.Message = Clean(enquiry.Message);

            var earlier = await this.FindResentAsync(enquiry);
            if (earlier.HasValue)
            {
                return earlier.Value;
            }

            await this.enquiries.AddAsync(enquiry);
            await this.enquiries.SaveChangesAsync();

            // After the save, never before it: the enquiry is what matters, and it is in the
            // database whether or not an email gets out. A notice that did not go leaves
            // NoticeSentOn empty, which is how such an enquiry is found.
            if (await this.emails.NoticeToTheBusinessAsync(enquiry))
            {
                enquiry.NoticeSentOn = DateTime.UtcNow;
                await this.enquiries.SaveChangesAsync();
            }

            await this.emails.AcknowledgementToTheSenderAsync(enquiry);

            return enquiry.Id;
        }

        // The same enquiry sent again within a few minutes is the first one sent twice: a double
        // click, Back and send again, a page reloaded on the browser's "send again?" question. It
        // is thanked like the first, and neither saved nor emailed again. An enquiry that says
        // anything different is a new one, however soon it comes. The address is compared in
        // lower case, since people type it both ways.
        private async Task<int?> FindResentAsync(Enquiry enquiry)
        {
            DateTime since = DateTime.UtcNow - ResentWindow;
            var email = enquiry.Email?.ToLowerInvariant();

            return await this.enquiries.AllAsNoTracking()
                .Where(x => x.CreatedOn >= since
                    && x.Kind == enquiry.Kind
                    && x.Email.ToLower() == email
                    && x.BusinessName == enquiry.BusinessName
                    && x.Message == enquiry.Message)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync();
        }
    }
}
