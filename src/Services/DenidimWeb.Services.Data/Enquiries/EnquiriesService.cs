namespace DenidimWeb.Services.Data.Enquiries
{
    using System;
    using System.Threading.Tasks;

    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels.Enquiries;

    public class EnquiriesService : IEnquiriesService
    {
        private readonly IRepository<Enquiry> enquiries;

        public EnquiriesService(IRepository<Enquiry> enquiries)
        {
            this.enquiries = enquiries;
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

        // The one path both forms are saved through, so an enquiry is cleaned the same way
        // whichever form it came from.
        private async Task<int> SaveAsync(Enquiry enquiry)
        {
            enquiry.Name = Clean(enquiry.Name);
            enquiry.Email = Clean(enquiry.Email);
            enquiry.Phone = Clean(enquiry.Phone);
            enquiry.BusinessName = Clean(enquiry.BusinessName);
            enquiry.Trade = Clean(enquiry.Trade);
            enquiry.CurrentWebsite = Clean(enquiry.CurrentWebsite);
            enquiry.Message = Clean(enquiry.Message);

            await this.enquiries.AddAsync(enquiry);
            await this.enquiries.SaveChangesAsync();

            return enquiry.Id;
        }
    }
}
