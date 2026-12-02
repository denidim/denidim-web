namespace DenidimWeb.Services.Data.Tests
{
    using System.Globalization;
    using System.Threading;

    using Xunit;

    public sealed class PriceTextTests
    {
        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        [Theory]
        [InlineData(35, "35")]
        [InlineData(750, "750")]
        [InlineData(2500, "2,500")]
        [InlineData(15000, "15,000")]
        public void WholePoundsAreWrittenWithNoPenceAndACommaForThousands(int amount, string expected)
        {
            Assert.Equal(Pound + expected, PriceText.Pounds(amount));
        }

        // A third of a price that does not divide by three.
        [Fact]
        public void PenceAreWrittenOnlyWhenThereAreSome()
        {
            Assert.Equal(Pound + "283.33", PriceText.Pounds(283.33m));
            Assert.Equal(Pound + "283.50", PriceText.Pounds(283.5m));
        }

        [Fact]
        public void APriceAServiceStartsAtSaysFrom()
        {
            Assert.Equal("from " + Pound + "750", PriceText.From(750));
        }

        // A service, an add-on and a level of support each keep a price the same way. One
        // place decides what "the price is where it starts" looks like on a page.
        [Fact]
        public void APriceIsWrittenAsItsRowKeepsIt()
        {
            Assert.Equal("from " + Pound + "600", PriceText.Of(600, isFrom: true));
            Assert.Equal(Pound + "350", PriceText.Of(350, isFrom: false));
        }

        // "£60 for each 20": the price of an add-on that is sold by the piece. Every page that
        // lists the add-on writes it this way.
        [Fact]
        public void APriceThatIsNotForTheWholeThingSaysWhatItBuys()
        {
            Assert.Equal(Pound + "60 for each 20", PriceText.Of(60, isFrom: false, note: "for each 20"));
            Assert.Equal("from " + Pound + "600", PriceText.Of(600, isFrom: true, note: null));
            Assert.Equal(Pound + "350", PriceText.Of(350, isFrom: false, note: string.Empty));
        }

        // A server set up in another language writes 2500 as "2.500" or "2 500" when asked for
        // a number in its own way. A price on the site must not depend on that.
        [Fact]
        public void APriceIsWrittenTheSameWayWhateverTheLanguageOfTheMachine()
        {
            CultureInfo before = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");

                Assert.Equal(Pound + "2,500", PriceText.Pounds(2500));
                Assert.Equal(Pound + "283.33", PriceText.Pounds(283.33m));
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = before;
            }
        }
    }
}
