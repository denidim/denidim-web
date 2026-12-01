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

        public async Task<int> CreateAsync(EnquiryInputModel input, EnquiryKind kind)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            var enquiry = new Enquiry
            {
                Kind = kind,
                Name = Clean(input.Name),
                Email = Clean(input.Email),
                Phone = Clean(input.Phone),
                BusinessName = Clean(input.BusinessName),
                Sector = Clean(input.Sector),
                CurrentWebsite = Clean(input.CurrentWebsite),
                Message = Clean(input.Message),
            };

            await this.enquiries.AddAsync(enquiry);
            await this.enquiries.SaveChangesAsync();

            return enquiry.Id;
        }

        // A field left empty, or filled with spaces only, is kept as "nothing", never as an
        // empty text: the two would otherwise have to be told apart everywhere the value is read.
        private static string Clean(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
