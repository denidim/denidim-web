namespace DenidimWeb.Web.Tests
{
    using Xunit;

    // The one title a page shows in the tab, in Google and on a share card.
    public class PageTitleTests
    {
        [Fact]
        public void APageThatNamesNoEndingKeepsTheBusinessName()
        {
            Assert.Equal("Privacy Policy - Denidim Web Services", PageTitle.Full("Privacy Policy", null));
        }

        [Fact]
        public void ATitleThatSaysItAllStandsAsItIs()
        {
            Assert.Equal("Denidim Web Services", PageTitle.Full("Denidim Web Services", PageTitle.NoEnding));
        }

        [Fact]
        public void APageMayEndItsTitleWithWhatTheVisitorCanDoThere()
        {
            Assert.Equal("Our Work - See Live Websites", PageTitle.Full("Our Work", "See Live Websites"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void APageWithNoTitleOfItsOwnShowsTheBusinessName(string title)
        {
            Assert.Equal("Denidim Web Services", PageTitle.Full(title, null));
        }
    }
}
