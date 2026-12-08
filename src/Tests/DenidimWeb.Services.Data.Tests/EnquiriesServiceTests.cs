namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Data.Repositories;
    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Web.ViewModels.Enquiries;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    public sealed class EnquiriesServiceTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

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

            // Its email has not gone yet: nothing sends one in this step.
            Assert.Null(saved.NoticeSentOn);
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

        // Each call gets a context of its own, as each request of the site does.
        private async Task<int> CreateContactAsync(ContactInputModel input)
        {
            using ApplicationDbContext context = this.database.NewContext();
            var service = new EnquiriesService(new EfRepository<Enquiry>(context));

            return await service.CreateContactAsync(input);
        }

        private async Task<int> CreateConceptAsync(ConceptInputModel input)
        {
            using ApplicationDbContext context = this.database.NewContext();
            var service = new EnquiriesService(new EfRepository<Enquiry>(context));

            return await service.CreateConceptAsync(input);
        }

        private async Task<Enquiry> ReadAsync(int id)
        {
            using ApplicationDbContext context = this.database.NewContext();
            return await context.Enquiries.SingleAsync(x => x.Id == id);
        }
    }
}
