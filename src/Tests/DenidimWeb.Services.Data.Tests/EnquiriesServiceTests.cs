namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Services.Data.Emails;
    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Web.ViewModels.Enquiries;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging.Abstractions;

    using Xunit;

    public sealed class EnquiriesServiceTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();
        private readonly FakeEmailSender sender = new FakeEmailSender();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task AConceptIsSavedWithEveryAnswerItsKindAndTheMomentItArrived()
        {
            DateTime before = DateTime.UtcNow;

            var id = await this.CreateConceptAsync(new ConceptInputModel
            {
                BusinessName = "Example Garage",
                Trade = "Car repairs in Sutton",
                CurrentWebsite = "example.com",
                Name = "Ada Example",
                Email = "ada@example.com",
                Phone = "07700 900123",
                Message = "We would like it in green.",
                HeardAbout = "GoogleMaps",
            });

            Enquiry saved = await this.ReadAsync(id);

            Assert.Equal(EnquiryKind.HomepageConcept, saved.Kind);
            Assert.Equal("Example Garage", saved.BusinessName);
            Assert.Equal("Car repairs in Sutton", saved.Trade);
            Assert.Equal("example.com", saved.CurrentWebsite);
            Assert.Equal("Ada Example", saved.Name);
            Assert.Equal("ada@example.com", saved.Email);
            Assert.Equal("07700 900123", saved.Phone);
            Assert.Equal("We would like it in green.", saved.Message);
            Assert.Equal(HeardAbout.GoogleMaps, saved.HeardAbout);

            // The moment it arrived is what the time it may be kept is counted from.
            Assert.InRange(saved.CreatedOn, before, DateTime.UtcNow);
        }

        // The business hears of it, the visitor is told it arrived, and the enquiry says when
        // the business's email went.
        [Fact]
        public async Task ASentFormIsOneRowAndTwoEmails()
        {
            DateTime before = DateTime.UtcNow;

            var id = await this.CreateConceptAsync(Concept());

            Enquiry saved = await this.ReadAsync(id);
            Assert.NotNull(saved.NoticeSentOn);
            Assert.InRange(saved.NoticeSentOn.Value, before, DateTime.UtcNow);
            Assert.Equal(1, await this.CountAsync());

            Assert.Equal(2, this.sender.Sent.Count);
            Assert.Equal(GlobalConstants.ContactEmail, this.sender.Sent[0].To);
            Assert.Equal("ada@example.com", this.sender.Sent[1].To);
        }

        // A double click, Back and send again, or a page reloaded on the browser's "send
        // again?" question would otherwise give the business two enquiries and the visitor two
        // emails for one form.
        [Fact]
        public async Task TheSameEnquirySentAgainIsKeptAndEmailedOnce()
        {
            var first = await this.CreateConceptAsync(Concept());

            ConceptInputModel again = Concept();
            again.Email = " ADA@Example.com ";
            var second = await this.CreateConceptAsync(again);

            Assert.Equal(first, second);
            Assert.Equal(1, await this.CountAsync());
            Assert.Equal(2, this.sender.Sent.Count);
        }

        // However soon it comes, an enquiry that says anything different is a new one, and so is
        // the same words sent through the other form.
        [Fact]
        public async Task AnEnquiryThatSaysAnythingDifferentIsANewOne()
        {
            await this.CreateConceptAsync(Concept());

            ConceptInputModel otherMessage = Concept();
            otherMessage.Message = "We would like it in blue.";
            await this.CreateConceptAsync(otherMessage);

            ConceptInputModel otherBusiness = Concept();
            otherBusiness.BusinessName = "Example Tyres";
            await this.CreateConceptAsync(otherBusiness);

            ConceptInputModel otherAddress = Concept();
            otherAddress.Email = "bea@example.com";
            await this.CreateConceptAsync(otherAddress);

            await this.CreateContactAsync(new ContactInputModel
            {
                Name = "Ada Example",
                Email = "ada@example.com",
                Message = "We would like it in green.",
            });

            Assert.Equal(5, await this.CountAsync());
            Assert.Equal(10, this.sender.Sent.Count);
        }

        [Fact]
        public async Task TheSameEnquiryElevenMinutesLaterIsANewOne()
        {
            var first = await this.CreateConceptAsync(Concept());

            using (ApplicationDbContext context = this.database.NewContext())
            {
                Enquiry saved = await context.Enquiries.SingleAsync(x => x.Id == first);
                saved.CreatedOn = DateTime.UtcNow.AddMinutes(-11);
                await context.SaveChangesAsync();
            }

            var second = await this.CreateConceptAsync(Concept());

            Assert.NotEqual(first, second);
            Assert.Equal(2, await this.CountAsync());
            Assert.Equal(4, this.sender.Sent.Count);
        }

        // The enquiry is saved before any email is sent, so a notice that did not go loses
        // nothing: the enquiry is found by its empty NoticeSentOn, and the visitor is still told
        // it arrived.
        [Fact]
        public async Task ANoticeThatDoesNotGoLeavesTheEnquirySavedAndUnmarked()
        {
            this.sender.Refuses = to => to == GlobalConstants.ContactEmail;

            var id = await this.CreateConceptAsync(Concept());

            Enquiry saved = await this.ReadAsync(id);
            Assert.Null(saved.NoticeSentOn);
            Assert.Equal("ada@example.com", Assert.Single(this.sender.Sent).To);
        }

        // With the email service down, the visitor is still thanked: nothing is thrown, and the
        // enquiry waits in the database.
        [Fact]
        public async Task ASenderThatFailsThrowsNothingAndTheEnquiryStaysSaved()
        {
            this.sender.Refuses = to => true;

            var id = await this.CreateContactAsync(
                new ContactInputModel { Name = "Ada Example", Email = "ada@example.com", Message = "Hello" });

            Enquiry saved = await this.ReadAsync(id);
            Assert.Null(saved.NoticeSentOn);
            Assert.Empty(this.sender.Sent);
        }

        [Fact]
        public async Task AContactIsSavedWithItsAnswersAndItsKind()
        {
            var id = await this.CreateContactAsync(new ContactInputModel
            {
                Name = "Ada Example",
                Email = "ada@example.com",
                Phone = "020 7946 0958",
                Message = "How long does a website take?",
                HeardAbout = "Recommended",
            });

            Enquiry saved = await this.ReadAsync(id);

            Assert.Equal(EnquiryKind.Contact, saved.Kind);
            Assert.Equal("Ada Example", saved.Name);
            Assert.Equal("ada@example.com", saved.Email);
            Assert.Equal("020 7946 0958", saved.Phone);
            Assert.Equal("How long does a website take?", saved.Message);
            Assert.Equal(HeardAbout.Recommended, saved.HeardAbout);
            Assert.Null(saved.BusinessName);
            Assert.Null(saved.Trade);
            Assert.Null(saved.CurrentWebsite);
        }

        // A field left empty is kept as "nothing", never as an empty text, and what was typed
        // loses the spaces around it. Both forms go through the same path.
        [Fact]
        public async Task SpacesAroundAValueAreDroppedAndAnEmptyFieldIsKeptAsNothing()
        {
            var contactId = await this.CreateContactAsync(new ContactInputModel
            {
                Name = "  Ada Example ",
                Email = " ada@example.com  ",
                Phone = "   ",
                Message = "\tHello\n",
            });

            var conceptId = await this.CreateConceptAsync(new ConceptInputModel
            {
                BusinessName = " Example Garage ",
                Trade = "Car repairs ",
                CurrentWebsite = " ",
                Name = "Ada Example",
                Email = "ada@example.com",
                Message = string.Empty,
            });

            Enquiry contact = await this.ReadAsync(contactId);
            Assert.Equal("Ada Example", contact.Name);
            Assert.Equal("ada@example.com", contact.Email);
            Assert.Null(contact.Phone);
            Assert.Equal("Hello", contact.Message);
            Assert.Equal(HeardAbout.NotSaid, contact.HeardAbout);

            Enquiry concept = await this.ReadAsync(conceptId);
            Assert.Equal("Example Garage", concept.BusinessName);
            Assert.Equal("Car repairs", concept.Trade);
            Assert.Null(concept.CurrentWebsite);
            Assert.Null(concept.Message);
        }

        // An enquiry holds a person's details, so one that is deleted is gone from the table,
        // not kept under a "deleted" mark.
        [Fact]
        public async Task AnEnquiryThatIsDeletedIsGone()
        {
            var id = await this.CreateContactAsync(
                new ContactInputModel { Name = "Ada Example", Email = "ada@example.com", Message = "Hello" });

            using (ApplicationDbContext context = this.database.NewContext())
            {
                var repository = new EfRepository<Enquiry>(context);
                repository.Delete(await context.Enquiries.SingleAsync(x => x.Id == id));
                await repository.SaveChangesAsync();
            }

            using ApplicationDbContext fresh = this.database.NewContext();
            Assert.Equal(0, await fresh.Enquiries.IgnoreQueryFilters().CountAsync());
        }

        [Fact]
        public async Task NothingToSaveIsAMistakeInTheCodeAndSaysSo()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => this.CreateContactAsync(null));
            await Assert.ThrowsAsync<ArgumentNullException>(() => this.CreateConceptAsync(null));
        }

        private static ConceptInputModel Concept()
        {
            return new ConceptInputModel
            {
                BusinessName = "Example Garage",
                Trade = "Car repairs in Sutton",
                Name = "Ada Example",
                Email = "ada@example.com",
                Message = "We would like it in green.",
            };
        }

        // Each call gets a context of its own, as each request of the site does. The emails are
        // the real ones, through a sender that sends nothing.
        private EnquiriesService Service(ApplicationDbContext context)
        {
            return new EnquiriesService(
                new EfRepository<Enquiry>(context),
                new EnquiryEmails(this.sender, NullLogger<EnquiryEmails>.Instance));
        }

        private async Task<int> CreateContactAsync(ContactInputModel input)
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await this.Service(context).CreateContactAsync(input);
        }

        private async Task<int> CreateConceptAsync(ConceptInputModel input)
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await this.Service(context).CreateConceptAsync(input);
        }

        private async Task<Enquiry> ReadAsync(int id)
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await context.Enquiries.SingleAsync(x => x.Id == id);
        }

        private async Task<int> CountAsync()
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await context.Enquiries.CountAsync();
        }
    }
}
