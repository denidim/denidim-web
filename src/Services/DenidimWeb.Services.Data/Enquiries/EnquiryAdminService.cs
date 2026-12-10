namespace DenidimWeb.Services.Data.Enquiries
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels.Administration.Enquiries;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;

    // The enquiries in the admin panel. Two marks are worked out here. "Email not sent": the
    // email that tells the business about it did not go (NoticeSentOn is empty), so it is not
    // in the inbox and has to be answered from the panel. "Over the keep time": it arrived
    // longer ago than /privacy says an enquiry is kept (EnquiryRules.KeepMonths). The site
    // cannot know of a reply sent later or that an enquiry became a job, so it only marks one,
    // and the developer decides whether to delete it.
    public class EnquiryAdminService : IEnquiryAdminService
    {
        // "10 Dec 2026, 09:42". The invariant culture writes the month in English whatever the
        // server's own culture is.
        private const string ShownFormat = "d MMM yyyy, HH:mm";

        // The moment itself, in UTC, for a time element's datetime attribute.
        private const string MachineFormat = "yyyy-MM-dd'T'HH:mm'Z'";

        private readonly IRepository<Enquiry> enquiries;
        private readonly ILogger<EnquiryAdminService> logger;

        public EnquiryAdminService(IRepository<Enquiry> enquiries, ILogger<EnquiryAdminService> logger)
        {
            this.enquiries = enquiries;
            this.logger = logger;
        }

        public async Task<EnquiryListViewModel> GetListAsync()
        {
            DateTime oldestKept = OldestKept();

            var rows = await this.enquiries.AllAsNoTracking()
                .OrderByDescending(enquiry => enquiry.CreatedOn)
                .ThenByDescending(enquiry => enquiry.Id)
                .Select(enquiry => new
                {
                    enquiry.Id,
                    enquiry.CreatedOn,
                    enquiry.Kind,
                    enquiry.Name,
                    enquiry.Email,
                    EmailNotSent = enquiry.NoticeSentOn == null,
                    IsOverKeepTime = enquiry.CreatedOn < oldestKept,
                })
                .ToListAsync();

            return new EnquiryListViewModel
            {
                Summary = SummaryOf(rows.Count),
                KeepMonths = EnquiryRules.KeepMonths,
                Rows = rows
                    .Select(row => new EnquiryRowViewModel
                    {
                        Id = row.Id,
                        ArrivedOn = Shown(row.CreatedOn),
                        ArrivedOnMachine = Machine(row.CreatedOn),
                        Form = FormOf(row.Kind),
                        Name = row.Name,
                        Email = row.Email,
                        EmailNotSent = row.EmailNotSent,
                        IsOverKeepTime = row.IsOverKeepTime,
                    })
                    .ToList(),
            };
        }

        public async Task<EnquiryPageViewModel> GetAsync(int id)
        {
            Enquiry enquiry = await this.enquiries.AllAsNoTracking()
                .FirstOrDefaultAsync(enquiry => enquiry.Id == id);
            if (enquiry == null)
            {
                return null;
            }

            return new EnquiryPageViewModel
            {
                Id = enquiry.Id,
                ArrivedOn = Shown(enquiry.CreatedOn),
                ArrivedOnMachine = Machine(enquiry.CreatedOn),
                Form = FormOf(enquiry.Kind),
                Name = enquiry.Name,
                Email = enquiry.Email,
                Phone = OrNull(enquiry.Phone),
                PhoneLink = PhoneLinkOf(enquiry.Phone),
                BusinessName = OrNull(enquiry.BusinessName),
                Trade = OrNull(enquiry.Trade),
                CurrentWebsite = OrNull(enquiry.CurrentWebsite),
                Message = OrNull(enquiry.Message),
                HeardAbout = HeardAboutAnswers.LineOf(enquiry.HeardAbout) ?? "Not said",
                EmailToInbox = enquiry.NoticeSentOn == null ? "Not sent" : "Sent " + Shown(enquiry.NoticeSentOn.Value),
                EmailNotSent = enquiry.NoticeSentOn == null,
                IsOverKeepTime = enquiry.CreatedOn < OldestKept(),
                KeepMonths = EnquiryRules.KeepMonths,
            };
        }

        // An enquiry holds a person's details and has no "deleted" mark, so deleting takes the
        // row out of the table. The log keeps its number only: nothing the visitor typed.
        public async Task<bool> DeleteAsync(int id)
        {
            Enquiry enquiry = await this.enquiries.All().FirstOrDefaultAsync(enquiry => enquiry.Id == id);
            if (enquiry == null)
            {
                return false;
            }

            this.enquiries.Delete(enquiry);
            await this.enquiries.SaveChangesAsync();

            this.logger.LogInformation("Enquiry {EnquiryId} was deleted in the admin panel.", id);
            return true;
        }

        // The marks are counted by the same two rules as the list's, so a figure and the rows it
        // leads to agree.
        public async Task<EnquiryFiguresViewModel> GetFiguresAsync()
        {
            DateTime oldestKept = OldestKept();
            IQueryable<Enquiry> all = this.enquiries.AllAsNoTracking();

            return new EnquiryFiguresViewModel
            {
                All = await all.CountAsync(),
                EmailNotSent = await all.CountAsync(enquiry => enquiry.NoticeSentOn == null),
                OverKeepTime = await all.CountAsync(enquiry => enquiry.CreatedOn < oldestKept),
                KeepMonths = EnquiryRules.KeepMonths,
            };
        }

        // An enquiry that arrived before this moment is over the keep time.
        private static DateTime OldestKept()
        {
            return DateTime.UtcNow.AddMonths(-EnquiryRules.KeepMonths);
        }

        private static string SummaryOf(int count)
        {
            return count switch
            {
                0 => "No enquiries yet.",
                1 => "1 enquiry.",
                _ => count.ToString(CultureInfo.InvariantCulture) + " enquiries, the newest first.",
            };
        }

        // Which form it came through, in the panel's short words.
        private static string FormOf(EnquiryKind kind)
        {
            return kind == EnquiryKind.HomepageConcept ? "Free concept" : "Contact";
        }

        private static string Shown(DateTime utc)
        {
            return UkTime.FromUtc(utc).ToString(ShownFormat, CultureInfo.InvariantCulture);
        }

        private static string Machine(DateTime utc)
        {
            return utc.ToString(MachineFormat, CultureInfo.InvariantCulture);
        }

        private static string OrNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        // A tel: link holds the digits alone, with the plus sign in front kept: "07700 900123"
        // dials as 07700900123, and "+44 7700 900123" as +447700900123.
        private static string PhoneLinkOf(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return null;
            }

            var trimmed = phone.Trim();
            var digits = new string(trimmed.Where(char.IsAsciiDigit).ToArray());

            return trimmed.StartsWith('+') ? "+" + digits : digits;
        }
    }
}
