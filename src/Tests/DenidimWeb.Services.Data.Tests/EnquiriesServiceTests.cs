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
        public async Task AnEnquiryIsSavedWithItsKindAndTheMomentItArrived()
        {
            DateTime before = DateTime.UtcNow;

            var id = await this.CreateAsync(
                new EnquiryInputModel
                {
                    Name = "Ada Example",
                    Email = "ada@example.com",
                    Phone = "07000 000000",
                    BusinessName = "Example Garage",
                    Trade = "Car repairs",
                    CurrentWebsite = "example.com",
                    Message = "We need a new website.",
                },
                EnquiryKind.HomepageConcept);

            using ApplicationDbContext context = this.database.NewContext();
            Enquiry saved = await context.Enquiries.SingleAsync(x => x.Id == id);

            Assert.Equal(EnquiryKind.HomepageConcept, saved.Kind);
            Assert.Equal("Ada Example", saved.Name);
            Assert.Equal("ada@example.com", saved.Email);
            Assert.Equal("07000 000000", saved.Phone);
            Assert.Equal("Example Garage", saved.BusinessName);
            Assert.Equal("Car repairs", saved.Trade);
            Assert.Equal("example.com", saved.CurrentWebsite);
            Assert.Equal("We need a new website.", saved.Message);

            // The moment it arrived is what the time it may be kept is counted from.
            Assert.InRange(saved.CreatedOn, before, DateTime.UtcNow);
        }

        // A field left empty is kept as "nothing", never as an empty text, and what was typed
        // loses the spaces around it.
        [Fact]
        public async Task SpacesAroundAValueAreDroppedAndAnEmptyFieldIsKeptAsNothing()
        {
            var id = await this.CreateAsync(
                new EnquiryInputModel
                {
                    Name = "  Ada Example ",
                    Email = " ada@example.com  ",
                    Phone = "   ",
                    BusinessName = string.Empty,
                    Message = "\tHello\n",
                },
                EnquiryKind.Contact);

            using ApplicationDbContext context = this.database.NewContext();
            Enquiry saved = await context.Enquiries.SingleAsync(x => x.Id == id);

            Assert.Equal(EnquiryKind.Contact, saved.Kind);
            Assert.Equal("Ada Example", saved.Name);
            Assert.Equal("ada@example.com", saved.Email);
            Assert.Null(saved.Phone);
            Assert.Null(saved.BusinessName);
            Assert.Null(saved.Trade);
            Assert.Null(saved.CurrentWebsite);
            Assert.Equal("Hello", saved.Message);
        }

        // An enquiry holds a person's details, so one that is deleted is gone from the table,
        // not kept under a "deleted" mark.
        [Fact]
        public async Task AnEnquiryThatIsDeletedIsGone()
        {
            var id = await this.CreateAsync(
                new EnquiryInputModel { Name = "Ada Example", Email = "ada@example.com", Message = "Hello" },
                EnquiryKind.Contact);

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
            using ApplicationDbContext context = this.database.NewContext();
            var service = new EnquiriesService(new EfRepository<Enquiry>(context));

            await Assert.ThrowsAsync<ArgumentNullException>(() => service.CreateAsync(null, EnquiryKind.Contact));
        }

        private async Task<int> CreateAsync(EnquiryInputModel input, EnquiryKind kind)
        {
            using ApplicationDbContext context = this.database.NewContext();
            var service = new EnquiriesService(new EfRepository<Enquiry>(context));

            return await service.CreateAsync(input, kind);
        }
    }
}
