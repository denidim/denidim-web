namespace DenidimWeb.Services.Data.Tests
{
    using System.Collections.Generic;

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
    }
}
