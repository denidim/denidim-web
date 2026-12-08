namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Infrastructure;
    using Microsoft.EntityFrameworkCore.Metadata;

    using Xunit;

    // The checks the database keeps on an enquiry (EnquiryConfiguration). The forms refuse the
    // same things first; these are what stops a mistake in the code. Run on Sqlite, so they also
    // prove that the SQL of each check is read the same there as on PostgreSQL.
    public sealed class EnquiryChecksTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Fact]
        public async Task AWholeConceptAndAWholeContactAreKept()
        {
            await this.SaveAsync(Concept());
            await this.SaveAsync(Contact());

            using ApplicationDbContext context = this.database.NewContext();
            Assert.Equal(2, await context.Enquiries.CountAsync());
        }

        [Fact]
        public async Task ABlankNameIsRefused()
        {
            Enquiry enquiry = Contact();
            enquiry.Name = "   ";

            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(enquiry));
        }

        [Fact]
        public async Task ABlankEmailIsRefused()
        {
            Enquiry enquiry = Contact();
            enquiry.Email = " ";

            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(enquiry));
        }

        // The check has to ask for the column with IS NOT NULL: a comparison with an empty
        // column is unknown, and a check whose answer is unknown passes.
        [Fact]
        public async Task AConceptWithNoBusinessNameIsRefused()
        {
            Enquiry enquiry = Concept();
            enquiry.BusinessName = null;

            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(enquiry));
        }

        [Fact]
        public async Task AConceptWithABlankTradeIsRefused()
        {
            Enquiry enquiry = Concept();
            enquiry.Trade = " ";

            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(enquiry));
        }

        [Fact]
        public async Task AContactWithNoMessageIsRefused()
        {
            Enquiry enquiry = Contact();
            enquiry.Message = null;

            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(enquiry));
        }

        // The fields one form asks for are not asked of the other.
        [Fact]
        public async Task AContactNeedsNoBusinessNameAndAConceptNeedsNoMessage()
        {
            Enquiry contact = Contact();
            contact.BusinessName = null;
            contact.Trade = null;

            Enquiry concept = Concept();
            concept.Message = null;

            await this.SaveAsync(contact);
            await this.SaveAsync(concept);
        }

        [Fact]
        public async Task AKindThatIsNotOnTheListIsRefused()
        {
            Enquiry enquiry = Contact();
            enquiry.Kind = (EnquiryKind)3;

            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(enquiry));
        }

        [Fact]
        public async Task AnAnswerThatIsNotOnTheListIsRefused()
        {
            Enquiry enquiry = Contact();
            enquiry.HeardAbout = (HeardAbout)10;

            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(enquiry));
        }

        // The checks of the two lists are built from their enums. A new kind or answer changes
        // the check, the test that the model has no change without a migration
        // (ModelMigrationsTests) then fails until the migration is made, and this one shows
        // what the check became.
        [Fact]
        public void TheChecksOfTheTwoListsHoldEveryNumberOfTheirEnums()
        {
            using ApplicationDbContext context = this.database.NewContext();
            var checks = context.GetService<IDesignTimeModel>().Model
                .FindEntityType(typeof(Enquiry))
                .GetCheckConstraints()
                .ToDictionary(x => x.ModelName, x => x.Sql);

            Assert.Equal("\"Kind\" IN (1, 2)", checks["CK_Enquiries_Kind"]);
            Assert.Equal("\"HeardAbout\" IN (0, 1, 2, 3, 4, 5, 6, 7, 8, 9)", checks["CK_Enquiries_HeardAbout"]);
        }

        private static Enquiry Concept()
        {
            return new Enquiry
            {
                Kind = EnquiryKind.HomepageConcept,
                Name = "Ada Example",
                Email = "ada@example.com",
                BusinessName = "Example Garage",
                Trade = "Car repairs in Sutton",
                HeardAbout = HeardAbout.GoogleSearch,
            };
        }

        private static Enquiry Contact()
        {
            return new Enquiry
            {
                Kind = EnquiryKind.Contact,
                Name = "Ada Example",
                Email = "ada@example.com",
                Message = "How long does a website take?",
            };
        }

        private async Task SaveAsync(Enquiry enquiry)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.Enquiries.Add(enquiry);
            await context.SaveChangesAsync();
        }
    }
}
