namespace DenidimWeb.Services.Data.Dashboard
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Common.Repositories;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Services.Data.SiteCounts;
    using DenidimWeb.Web.ViewModels.Administration.Dashboard;

    using Microsoft.EntityFrameworkCore;

    // The dashboard's two tables. The visits, the forms opened and the taps are the daily sums
    // the pages' script sends in (SiteCountsService). The forms sent and the answers to "How did
    // you hear about us?" are the enquiries, counted from the day the count began, so that the
    // rows can be read against each other: an enquiry from before then has no visit beside it.
    public class DashboardService : IDashboardService
    {
        // The shorter period of both tables: today and the 29 days before it.
        public const int RecentDays = 30;

        // "12 November 2026". The invariant culture writes the month in English whatever the
        // server's own culture is.
        private const string DayFormat = "d MMMM yyyy";

        private const string MachineDayFormat = "yyyy-MM-dd";

        private readonly ISiteCountsService siteCounts;
        private readonly IRepository<Enquiry> enquiries;

        public DashboardService(ISiteCountsService siteCounts, IRepository<Enquiry> enquiries)
        {
            this.siteCounts = siteCounts;
            this.enquiries = enquiries;
        }

        public async Task<VisitorCountsViewModel> GetVisitorsAsync(bool sinceCountBegan)
        {
            Period period = await this.PeriodAsync(sinceCountBegan);
            IReadOnlyDictionary<SiteCountKind, int> counted = await this.siteCounts.GetTotalsAsync(period.Start);
            Dictionary<EnquiryKind, int> sent = await this.EnquiriesSince(period)
                .GroupBy(enquiry => enquiry.Kind)
                .Select(group => new { Kind = group.Key, Count = group.Count() })
                .ToDictionaryAsync(total => total.Kind, total => total.Count);

            return new VisitorCountsViewModel
            {
                IsSinceCountBegan = sinceCountBegan,
                CountingSince = period.CountingSince.ToString(DayFormat, CultureInfo.InvariantCulture),
                CountingSinceMachine = period.CountingSince.ToString(MachineDayFormat, CultureInfo.InvariantCulture),
                Rows = new[]
                {
                    Row("Visits on a phone", counted.GetValueOrDefault(SiteCountKind.VisitOnPhone)),
                    Row("Visits on a computer", counted.GetValueOrDefault(SiteCountKind.VisitOnComputer)),
                    Row("Free concept form opened", counted.GetValueOrDefault(SiteCountKind.ConceptOpened)),
                    Row("Free concept form sent", sent.GetValueOrDefault(EnquiryKind.HomepageConcept)),
                    Row("Contact form opened", counted.GetValueOrDefault(SiteCountKind.ContactOpened)),
                    Row("Contact form sent", sent.GetValueOrDefault(EnquiryKind.Contact)),
                    Row("Phone number tapped", counted.GetValueOrDefault(SiteCountKind.CallTapped)),
                    Row("Email address tapped", counted.GetValueOrDefault(SiteCountKind.EmailTapped)),
                },
            };
        }

        // The answers in the order the forms offer them, in the forms' own words, then the
        // enquiries that left the question alone.
        public async Task<CountTableViewModel> GetHeardAboutAsync(bool sinceCountBegan)
        {
            Period period = await this.PeriodAsync(sinceCountBegan);
            Dictionary<HeardAbout, int> answered = await this.EnquiriesSince(period)
                .GroupBy(enquiry => enquiry.HeardAbout)
                .Select(group => new { Answer = group.Key, Count = group.Count() })
                .ToDictionaryAsync(total => total.Answer, total => total.Count);

            return new CountTableViewModel
            {
                IsSinceCountBegan = sinceCountBegan,
                Rows = HeardAboutAnswers.Answers
                    .Select(answer => Row(HeardAboutAnswers.LineOf(answer), answered.GetValueOrDefault(answer)))
                    .Append(Row("Not said", answered.GetValueOrDefault(HeardAbout.NotSaid)))
                    .ToList(),
            };
        }

        private static CountRowViewModel Row(string label, int count)
        {
            return new CountRowViewModel { Label = label, Count = count };
        }

        // The days a table covers. The count's sums start on the period's first day, or on the
        // first day ever counted. The enquiries start on the later of the two, and before
        // anything is counted, on today: the day the count begins.
        private async Task<Period> PeriodAsync(bool sinceCountBegan)
        {
            DateOnly today = DateOnly.FromDateTime(UkTime.FromUtc(DateTime.UtcNow));
            DateOnly countingSince = await this.siteCounts.GetFirstDayAsync() ?? today;
            DateOnly? start = sinceCountBegan ? null : today.AddDays(1 - RecentDays);
            DateOnly enquiriesFrom = start.HasValue && start.Value > countingSince ? start.Value : countingSince;

            return new Period
            {
                Start = start,
                CountingSince = countingSince,
                EnquiriesSince = UkTime.ToUtc(enquiriesFrom.ToDateTime(TimeOnly.MinValue)),
            };
        }

        private IQueryable<Enquiry> EnquiriesSince(Period period)
        {
            return this.enquiries.AllAsNoTracking().Where(enquiry => enquiry.CreatedOn >= period.EnquiriesSince);
        }

        private sealed class Period
        {
            // The first day of the last 30, or none for every day counted.
            public DateOnly? Start { get; init; }

            public DateOnly CountingSince { get; init; }

            // The start of the first day an enquiry is counted on, as a moment in UTC.
            public DateTime EnquiriesSince { get; init; }
        }
    }
}
