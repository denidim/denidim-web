namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Threading.Tasks;

    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;

    using Xunit;

    // The database refuses a price below zero (the configurations of the services, the add-ons
    // and the levels of support). Sqlite keeps a decimal as text, so "Price" >= 0 compares text
    // there: these prove that it still refuses -1 and keeps 5, 10 and 750, which a comparison
    // of text could put on the wrong side of a number.
    public sealed class PriceChecksTests : IDisposable
    {
        private readonly TestDatabase database = new TestDatabase();

        public void Dispose()
        {
            this.database.Dispose();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(5)]
        [InlineData(10)]
        [InlineData(750)]
        public async Task APriceOfZeroOrMoreIsKept(int price)
        {
            await this.SaveAsync(Service(price, price, price));
            await this.SaveAsync(AddOn(price));
            await this.SaveAsync(Level(price));
        }

        [Fact]
        public async Task AServiceMayLeaveItsTwoOtherPricesEmpty()
        {
            await this.SaveAsync(Service(750, null, null));
        }

        [Fact]
        public async Task AServicesPriceBelowZeroIsRefused()
        {
            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(Service(-1, null, null)));
        }

        [Fact]
        public async Task AServicesDescriptionPriceBelowZeroIsRefused()
        {
            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(Service(750, -1, null)));
        }

        [Fact]
        public async Task AServicesHourPriceBelowZeroIsRefused()
        {
            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(Service(750, null, -1)));
        }

        [Fact]
        public async Task AnAddOnsPriceBelowZeroIsRefused()
        {
            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(AddOn(-1)));
        }

        [Fact]
        public async Task ALevelOfSupportsPriceBelowZeroIsRefused()
        {
            await Assert.ThrowsAsync<DbUpdateException>(() => this.SaveAsync(Level(-1)));
        }

        private static Service Service(decimal price, decimal? descriptionPrice, decimal? hourPrice)
        {
            return new Service
            {
                Slug = "example-service",
                Name = "Example service",
                MetaTitle = "Example service",
                MetaDescription = "Example service",
                Heading = "Example service",
                Summary = "What the example service gives.",
                Group = ServiceGroup.Built,
                Price = price,
                DescriptionPrice = descriptionPrice,
                HourPrice = hourPrice,
            };
        }

        private static AddOn AddOn(decimal price)
        {
            return new AddOn { Code = "example-add-on", Name = "Example add-on", Price = price };
        }

        private static SupportLevel Level(decimal price)
        {
            return new SupportLevel { Code = "example-level", Name = "Example level", Price = price };
        }

        private async Task SaveAsync(object row)
        {
            using ApplicationDbContext context = this.database.NewContext();
            context.Add(row);
            await context.SaveChangesAsync();
        }
    }
}
