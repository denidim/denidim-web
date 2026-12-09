namespace DenidimWeb.Services.Data.Tests
{
    using System.Collections.Generic;

    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.ViewModels.Services;

    using Xunit;

    public sealed class PriceMarksTests
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        private static readonly Dictionary<string, string> Prices = new Dictionary<string, string>
        {
            [PriceMarks.Price] = "from " + Pound + "2,500",
            [PriceMarks.Before] = Pound + "750",
            [PriceMarks.MoveUp] = Pound + "1,750",
        };

        [Fact]
        public void APriceIsWrittenOverItsMarkWhereverTheMarkStands()
        {
            string filled = PriceMarks.Fill("Website with booking {price}. From a {before} website you pay {move-up}, not {price}.", Prices);

            Assert.Equal(
                "Website with booking from " + Pound + "2,500. From a " + Pound + "750 website you pay " + Pound + "1,750, not from " + Pound + "2,500.",
                filled);
        }

        [Fact]
        public void ATextWithNoMarkComesBackAsItIs()
        {
            Assert.Equal("Up to 15 pages.", PriceMarks.Fill("Up to 15 pages.", Prices));
            Assert.Null(PriceMarks.Fill(null, Prices));
            Assert.Equal(string.Empty, PriceMarks.Fill(string.Empty, Prices));
        }

        // A service with no level of support has no price for {support}. The sentence stays on
        // the page with the mark showing, and the page still opens.
        [Fact]
        public void AMarkThereIsNoPriceForIsLeftInTheText()
        {
            string filled = PriceMarks.Fill("Then {support} a month, after {price}.", Prices);

            Assert.Equal("Then {support} a month, after from " + Pound + "2,500.", filled);
            Assert.Equal(new[] { "{support}" }, PriceMarks.In(filled));
        }

        // What a test of the seeded texts asks: is any mark left once the prices are in.
        [Fact]
        public void TheMarksInATextAreFoundOnceEach()
        {
            Assert.Equal(new[] { "{price}", "{suport}" }, PriceMarks.In("{price} and {suport}, then {price} again."));
            Assert.Empty(PriceMarks.In("A " + Pound + "50 deposit."));
            Assert.Empty(PriceMarks.In(null));
        }

        [Fact]
        public void SiteWideMarksAreBuiltFromServicePricesAndLeaveOutNullOptionalPrices()
        {
            var prices = new ServicePricesViewModel
            {
                Website = Pound + "750",
                WebsiteInThree = Pound + "250",
                WebsiteWithBooking = Pound + "2,500",
                OnlineShop = Pound + "3,000",
                CustomSystem = Pound + "5,000",
                BusinessOnline = Pound + "350",
                MoveUpToBooking = Pound + "1,750",
                Support = Pound + "35",
                LocalSeo = Pound + "240",
                SocialMedia = Pound + "180",
                Description = Pound + "500",
                Hour = null,
            };

            Dictionary<string, string> marks = PriceMarks.From(prices);

            Assert.Equal(Pound + "750", marks[PriceMarks.Website]);
            Assert.Equal(Pound + "250", marks[PriceMarks.WebsiteInThree]);
            Assert.Equal(Pound + "2,500", marks[PriceMarks.Booking]);
            Assert.Equal(Pound + "3,000", marks[PriceMarks.Shop]);
            Assert.Equal(Pound + "5,000", marks[PriceMarks.System]);
            Assert.Equal(Pound + "350", marks[PriceMarks.BusinessOnline]);
            Assert.Equal(Pound + "1,750", marks[PriceMarks.MoveUpBooking]);
            Assert.Equal(Pound + "35", marks[PriceMarks.Support]);
            Assert.Equal(Pound + "240", marks[PriceMarks.Seo]);
            Assert.Equal(Pound + "180", marks[PriceMarks.Social]);
            Assert.Equal(Pound + "500", marks[PriceMarks.Description]);
            Assert.False(marks.ContainsKey(PriceMarks.Hour));
        }

        // The marks of one service, as its own page and a question tied to it both read them.
        // Worked out in two places, the two drifted apart: {support} in a question was the
        // cheapest level, and on the service's page its own.
        [Fact]
        public void AServicesMarksAreItsOwnPriceItsLevelOfSupportAndTheStepBeforeIt()
        {
            var service = new Service
            {
                Price = 2500,
                IsPriceFrom = true,
                SupportLevel = new SupportLevel { Price = 80 },
                StepBefore = new Service { Price = 750 },
            };

            Dictionary<string, string> marks = PriceMarks.Of(service);

            Assert.Equal("from " + Pound + "2,500", marks[PriceMarks.Price]);
            Assert.Equal(Pound + "80", marks[PriceMarks.Support]);
            Assert.Equal(Pound + "750", marks[PriceMarks.Before]);
            Assert.Equal(Pound + "1,750", marks[PriceMarks.MoveUp]);
            Assert.False(marks.ContainsKey(PriceMarks.Description));
            Assert.False(marks.ContainsKey(PriceMarks.Hour));
        }
    }
}
