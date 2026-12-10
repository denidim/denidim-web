namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Web.ViewModels.Administration.Enquiries;

    using Microsoft.Extensions.Logging.Abstractions;

    using Xunit;

    // The enquiries in the admin panel, on a real database: the order of the list, the two
    // marks, one enquiry with everything that was typed, deleting one, and the dashboard's
    // figures.
    public sealed class EnquiryAdminServiceTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        // The newest is what is still to be answered, so it comes first.
        [Fact]
        public async Task TheListIsTheNewestFirstAndSaysHowManyThereAre()
        {
            await this.SaveAsync(Contact("Older Example", DateTime.UtcNow.AddDays(-3)));
            await this.SaveAsync(Contact("Newest Example", DateTime.UtcNow.AddHours(-1)));
            await this.SaveAsync(Contact("Middle Example", DateTime.UtcNow.AddDays(-1)));

            EnquiryListViewModel list = await this.GetListAsync();

            Assert.Equal(new[] { "Newest Example", "Middle Example", "Older Example" }, list.Rows.Select(row => row.Name));
            Assert.Equal("3 enquiries, the newest first.", list.Summary);
        }

        [Fact]
        public async Task AnEmptyListSaysThereAreNone()
        {
            EnquiryListViewModel list = await this.GetListAsync();

            Assert.Empty(list.Rows);
            Assert.Equal("No enquiries yet.", list.Summary);
        }

        // Without the mark an enquiry whose email did not go is in no inbox, and nobody answers
        // it.
        [Fact]
        public async Task TheEmailMarkIsOnOnlyWhenTheEmailDidNotGo()
        {
            Enquiry sent = Contact("Sent Example", DateTime.UtcNow.AddHours(-2));
            sent.NoticeSentOn = DateTime.UtcNow.AddHours(-2);
            var sentId = await this.SaveAsync(sent);
            var unsentId = await this.SaveAsync(Contact("Unsent Example", DateTime.UtcNow.AddHours(-1)));

            EnquiryListViewModel list = await this.GetListAsync();

            Assert.False(list.Rows.Single(row => row.Id == sentId).EmailNotSent);
            Assert.True(list.Rows.Single(row => row.Id == unsentId).EmailNotSent);
            Assert.False((await this.GetAsync(sentId)).EmailNotSent);
            Assert.True((await this.GetAsync(unsentId)).EmailNotSent);
        }

        // /privacy promises how long an enquiry is kept. The mark comes on once that time is
        // over, and not a day before.
        [Fact]
        public async Task TheKeepTimeMarkComesOnOnlyOnceTheKeepTimeIsOver()
        {
            DateTime keepTimeAgo = DateTime.UtcNow.AddMonths(-EnquiryRules.KeepMonths);
            var withinId = await this.SaveAsync(Contact("Within Example", keepTimeAgo.AddDays(1)));
            var overId = await this.SaveAsync(Contact("Over Example", keepTimeAgo.AddDays(-1)));

            EnquiryListViewModel list = await this.GetListAsync();

            Assert.Equal(EnquiryRules.KeepMonths, list.KeepMonths);
            Assert.False(list.Rows.Single(row => row.Id == withinId).IsOverKeepTime);
            Assert.True(list.Rows.Single(row => row.Id == overId).IsOverKeepTime);
            Assert.False((await this.GetAsync(withinId)).IsOverKeepTime);
            Assert.True((await this.GetAsync(overId)).IsOverKeepTime);
        }

        // The page of one enquiry is where it is answered from when its email did not go, so it
        // carries everything that was typed, the times as a UK clock showed them, and a phone
        // number a tel: link can dial.
        [Fact]
        public async Task OneEnquiryCarriesEverythingTypedInUkTime()
        {
            var id = await this.SaveAsync(new Enquiry
            {
                Kind = EnquiryKind.HomepageConcept,
                Name = "Ada Example",
                Email = "ada@example.com",
                Phone = "+44 7700 900123",
                BusinessName = "Example Garage",
                Trade = "Car repairs in Sutton",
                CurrentWebsite = "example.com",
                Message = "We would like it in green.",
                HeardAbout = HeardAbout.GoogleMaps,
                CreatedOn = new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc),
                NoticeSentOn = new DateTime(2026, 7, 1, 12, 1, 0, DateTimeKind.Utc),
            });

            EnquiryPageViewModel page = await this.GetAsync(id);

            Assert.Equal("1 Jul 2026, 13:00", page.ArrivedOn);
            Assert.Equal("2026-07-01T12:00Z", page.ArrivedOnMachine);
            Assert.Equal("Free concept", page.Form);
            Assert.Equal("Ada Example", page.Name);
            Assert.Equal("ada@example.com", page.Email);
            Assert.Equal("+44 7700 900123", page.Phone);
            Assert.Equal("+447700900123", page.PhoneLink);
            Assert.Equal("Example Garage", page.BusinessName);
            Assert.Equal("Car repairs in Sutton", page.Trade);
            Assert.Equal("example.com", page.CurrentWebsite);
            Assert.Equal("We would like it in green.", page.Message);
            Assert.Equal("Google Maps", page.HeardAbout);
            Assert.Equal("Sent 1 Jul 2026, 13:01", page.EmailToInbox);
        }

        // A box the form did not have, or the visitor left empty, is left off the page.
        [Fact]
        public async Task AnEmptyBoxIsLeftOffAndNoAnswerIsNotSaid()
        {
            Enquiry enquiry = Contact("Sam Example", DateTime.UtcNow);
            enquiry.Phone = string.Empty;
            var id = await this.SaveAsync(enquiry);

            EnquiryPageViewModel page = await this.GetAsync(id);

            Assert.Equal("Contact", page.Form);
            Assert.Null(page.Phone);
            Assert.Null(page.PhoneLink);
            Assert.Null(page.BusinessName);
            Assert.Null(page.Trade);
            Assert.Null(page.CurrentWebsite);
            Assert.Equal("Not said", page.HeardAbout);
            Assert.Equal("Not sent", page.EmailToInbox);
        }

        [Fact]
        public async Task ANumberWithNoEnquiryGivesNothing()
        {
            Assert.Null(await this.GetAsync(404));
        }

        // An enquiry holds a person's details, so a deleted one is gone from the table, not
        // hidden in it. The others stay.
        [Fact]
        public async Task ADeletedEnquiryIsGoneFromTheTableAndTheOthersStay()
        {
            var goneId = await this.SaveAsync(Contact("Gone Example", DateTime.UtcNow.AddHours(-2)));
            var keptId = await this.SaveAsync(Contact("Kept Example", DateTime.UtcNow.AddHours(-1)));

            bool deleted;
            using (ApplicationDbContext context = this.database.NewContext())
            {
                deleted = await NewService(context).DeleteAsync(goneId);
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            Assert.True(deleted);
            Assert.Equal(new[] { keptId }, fresh.Enquiries.Select(enquiry => enquiry.Id).ToArray());
        }

        // The dashboard's figures count by the list's own two rules, so a figure and the rows it
        // leads to agree.
        [Fact]
        public async Task TheFiguresCountEveryEnquiryAndEachMark()
        {
            DateTime keepTimeAgo = DateTime.UtcNow.AddMonths(-EnquiryRules.KeepMonths);
            Enquiry sent = Contact("Sent Example", DateTime.UtcNow.AddHours(-1));
            sent.NoticeSentOn = DateTime.UtcNow.AddHours(-1);
            await this.SaveAsync(sent);
            await this.SaveAsync(Contact("Unsent Example", DateTime.UtcNow.AddHours(-2)));
            await this.SaveAsync(Contact("Within Example", keepTimeAgo.AddDays(1)));
            await this.SaveAsync(Contact("Over Example", keepTimeAgo.AddDays(-1)));

            EnquiryFiguresViewModel figures;
            using (ApplicationDbContext context = this.database.NewContext())
            {
                figures = await NewService(context).GetFiguresAsync();
            }

            Assert.Equal(4, figures.All);
            Assert.Equal(3, figures.EmailNotSent);
            Assert.Equal(1, figures.OverKeepTime);
            Assert.Equal(EnquiryRules.KeepMonths, figures.KeepMonths);
        }

        [Fact]
        public async Task DeletingANumberWithNoEnquirySaysSo()
        {
            using ApplicationDbContext context = this.database.NewContext();

            Assert.False(await NewService(context).DeleteAsync(404));
        }

        private static EnquiryAdminService NewService(ApplicationDbContext context)
        {
            return new EnquiryAdminService(new EfRepository<Enquiry>(context), NullLogger<EnquiryAdminService>.Instance);
        }

        private static Enquiry Contact(string name, DateTime createdOn)
        {
            return new Enquiry
            {
                Kind = EnquiryKind.Contact,
                Name = name,
                Email = "sender@example.com",
                Message = "How long does a website take?",
                CreatedOn = createdOn,
            };
        }

        private async Task<int> SaveAsync(Enquiry enquiry)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.Enquiries.Add(enquiry);
            await context.SaveChangesAsync();
            return enquiry.Id;
        }

        private async Task<EnquiryListViewModel> GetListAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await NewService(context).GetListAsync();
        }

        private async Task<EnquiryPageViewModel> GetAsync(int id)
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await NewService(context).GetAsync(id);
        }
    }
}
