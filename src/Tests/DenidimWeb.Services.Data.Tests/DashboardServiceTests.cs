namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Services.Data.Dashboard;
    using DenidimWeb.Services.Data.SiteCounts;
    using DenidimWeb.Web.ViewModels.Administration.Dashboard;

    using Xunit;

    // The dashboard's two tables, on a real database: what visitors did, from the count's daily
    // sums and the enquiries, and how the people who sent an enquiry heard about us. Each for
    // the last 30 days or since counting began. The days are counted back from today in the UK,
    // as the service counts them.
    public sealed class DashboardServiceTests : IDisposable
    {
        private static readonly DateOnly Today = DateOnly.FromDateTime(UkTime.FromUtc(DateTime.UtcNow));

        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task TheEightRowsOfWhatVisitorsDidStandInTheirOrderWithTheirSums()
        {
            await this.CountAsync(Today, SiteCountKind.VisitOnPhone, 3);
            await this.CountAsync(Today, SiteCountKind.VisitOnComputer, 2);
            await this.CountAsync(Today, SiteCountKind.ConceptOpened, 4);
            await this.CountAsync(Today, SiteCountKind.ContactOpened, 5);
            await this.CountAsync(Today, SiteCountKind.CallTapped, 6);
            await this.CountAsync(Today, SiteCountKind.EmailTapped, 7);
            await this.SaveAsync(Enquiry(EnquiryKind.HomepageConcept, HeardAbout.NotSaid, DateTime.UtcNow));
            await this.SaveAsync(Enquiry(EnquiryKind.Contact, HeardAbout.NotSaid, DateTime.UtcNow));
            await this.SaveAsync(Enquiry(EnquiryKind.Contact, HeardAbout.NotSaid, DateTime.UtcNow));

            VisitorCountsViewModel table = await this.GetVisitorsAsync(sinceCountBegan: false);

            Assert.False(table.IsSinceCountBegan);
            Assert.Equal(
                new[]
                {
                    "Visits on a phone 3",
                    "Visits on a computer 2",
                    "Free concept form opened 4",
                    "Free concept form sent 1",
                    "Contact form opened 5",
                    "Contact form sent 2",
                    "Phone number tapped 6",
                    "Email address tapped 7",
                },
                table.Rows.Select(row => row.Label + " " + row.Count));
        }

        // A sum from 40 days ago is in the table since counting began, and not in the last 30
        // days. The note under the table names the first day counted.
        [Fact]
        public async Task TheTwoPeriodsOfWhatVisitorsDid()
        {
            DateOnly longAgo = Today.AddDays(-40);
            await this.CountAsync(longAgo, SiteCountKind.VisitOnPhone, 5);
            await this.CountAsync(Today.AddDays(-29), SiteCountKind.VisitOnPhone, 2);

            VisitorCountsViewModel recent = await this.GetVisitorsAsync(sinceCountBegan: false);
            VisitorCountsViewModel all = await this.GetVisitorsAsync(sinceCountBegan: true);

            Assert.Equal(2, CountOf(recent, "Visits on a phone"));
            Assert.Equal(7, CountOf(all, "Visits on a phone"));
            Assert.True(all.IsSinceCountBegan);
            Assert.Equal(longAgo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), all.CountingSinceMachine);
        }

        // The forms sent are counted from the day the count began, so that they can be read
        // against the forms opened: an enquiry from before then has no opening beside it.
        [Fact]
        public async Task AFormSentBeforeTheCountBeganIsNotCounted()
        {
            await this.CountAsync(Today.AddDays(-5), SiteCountKind.ContactOpened, 1);
            await this.SaveAsync(Enquiry(EnquiryKind.Contact, HeardAbout.GoogleSearch, DateTime.UtcNow.AddDays(-10)));
            await this.SaveAsync(Enquiry(EnquiryKind.Contact, HeardAbout.GoogleSearch, DateTime.UtcNow.AddDays(-1)));

            VisitorCountsViewModel table = await this.GetVisitorsAsync(sinceCountBegan: true);
            CountTableViewModel heard = await this.GetHeardAboutAsync(sinceCountBegan: true);

            Assert.Equal(1, CountOf(table, "Contact form sent"));
            Assert.Equal(1, CountOf(heard, "Google search"));
        }

        // Before anything is counted the count begins today, and the note says so.
        [Fact]
        public async Task BeforeAnyCountTheNoteNamesToday()
        {
            VisitorCountsViewModel table = await this.GetVisitorsAsync(sinceCountBegan: true);

            Assert.Equal(Today.ToString("d MMMM yyyy", CultureInfo.InvariantCulture), table.CountingSince);
            Assert.All(table.Rows, row => Assert.Equal(0, row.Count));
        }

        // The answers in the forms' own words and order, then the enquiries that left the
        // question alone.
        [Fact]
        public async Task HowPeopleHeardAboutUsHasEachAnswerOfTheFormsThenNotSaid()
        {
            await this.CountAsync(Today.AddDays(-40), SiteCountKind.VisitOnPhone, 1);
            await this.SaveAsync(Enquiry(EnquiryKind.Contact, HeardAbout.Recommended, DateTime.UtcNow));
            await this.SaveAsync(Enquiry(EnquiryKind.HomepageConcept, HeardAbout.Recommended, DateTime.UtcNow));
            await this.SaveAsync(Enquiry(EnquiryKind.Contact, HeardAbout.NotSaid, DateTime.UtcNow));
            await this.SaveAsync(Enquiry(EnquiryKind.Contact, HeardAbout.LinkedIn, DateTime.UtcNow.AddDays(-35)));

            CountTableViewModel recent = await this.GetHeardAboutAsync(sinceCountBegan: false);
            CountTableViewModel all = await this.GetHeardAboutAsync(sinceCountBegan: true);

            Assert.Equal(
                new[]
                {
                    "Google search 0",
                    "Google Maps 0",
                    "Facebook 0",
                    "Instagram 0",
                    "LinkedIn 0",
                    "Someone recommended you 2",
                    "A website you built 0",
                    "You got in touch with me 0",
                    "Somewhere else 0",
                    "Not said 1",
                },
                recent.Rows.Select(row => row.Label + " " + row.Count));
            Assert.Equal(1, CountOf(all, "LinkedIn"));
        }

        private static DashboardService NewService(ApplicationDbContext context)
        {
            return new DashboardService(
                new SiteCountsService(new EfRepository<SiteCount>(context)),
                new EfRepository<Enquiry>(context));
        }

        private static int CountOf(CountTableViewModel table, string label)
        {
            return table.Rows.Single(row => row.Label == label).Count;
        }

        private static Enquiry Enquiry(EnquiryKind kind, HeardAbout heardAbout, DateTime createdOn)
        {
            return new Enquiry
            {
                Kind = kind,
                Name = "Sam Example",
                Email = "sender@example.com",
                BusinessName = "Example Joinery",
                Trade = "Joiner",
                Message = "How long does a website take?",
                HeardAbout = heardAbout,
                CreatedOn = createdOn,
            };
        }

        private async Task CountAsync(DateOnly day, SiteCountKind kind, int times)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.SiteCounts.Add(new SiteCount { Day = day, Kind = kind, Count = times });
            await context.SaveChangesAsync();
        }

        private async Task SaveAsync(Enquiry enquiry)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.Enquiries.Add(enquiry);
            await context.SaveChangesAsync();
        }

        private async Task<VisitorCountsViewModel> GetVisitorsAsync(bool sinceCountBegan)
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await NewService(context).GetVisitorsAsync(sinceCountBegan);
        }

        private async Task<CountTableViewModel> GetHeardAboutAsync(bool sinceCountBegan)
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await NewService(context).GetHeardAboutAsync(sinceCountBegan);
        }
    }
}
