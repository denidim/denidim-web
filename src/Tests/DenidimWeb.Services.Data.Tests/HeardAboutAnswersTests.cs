namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Linq;

    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Enquiries;

    using Xunit;

    // How the word a form posts for "How did you hear about us?" is read back.
    public class HeardAboutAnswersTests
    {
        // A new answer added to the enum and left off the list would never be offered.
        [Fact]
        public void EveryAnswerButNotSaidIsOfferedInTheOrderOfItsNumber()
        {
            Assert.Equal(
                Enum.GetValues<HeardAbout>().Where(x => x != HeardAbout.NotSaid),
                HeardAboutAnswers.Answers);
        }

        // An answer with no line would show as a blank choice on a form and a blank row in an
        // email, and two answers with one line could not be told apart.
        [Fact]
        public void EveryAnswerOfferedHasALineOfItsOwnAndNotSaidHasNone()
        {
            var lines = HeardAboutAnswers.Answers.Select(HeardAboutAnswers.LineOf).ToList();

            Assert.All(lines, line => Assert.False(string.IsNullOrWhiteSpace(line)));
            Assert.Equal(lines.Count, lines.Distinct().Count());
            Assert.Null(HeardAboutAnswers.LineOf(HeardAbout.NotSaid));
        }

        [Theory]
        [InlineData("GoogleSearch", HeardAbout.GoogleSearch)]
        [InlineData("GoogleMaps", HeardAbout.GoogleMaps)]
        [InlineData("Facebook", HeardAbout.Facebook)]
        [InlineData("Instagram", HeardAbout.Instagram)]
        [InlineData("LinkedIn", HeardAbout.LinkedIn)]
        [InlineData("Recommended", HeardAbout.Recommended)]
        [InlineData("CustomerSite", HeardAbout.CustomerSite)]
        [InlineData("WeGotInTouch", HeardAbout.WeGotInTouch)]
        [InlineData("SomewhereElse", HeardAbout.SomewhereElse)]
        [InlineData(" Facebook ", HeardAbout.Facebook)]
        public void TheWordOfAnAnswerIsReadAsThatAnswer(string word, HeardAbout answer)
        {
            Assert.Equal(answer, HeardAboutAnswers.Read(word));
        }

        // A number is no word of the list, even one that is an answer's number: Enum.TryParse
        // would have taken "5" for LinkedIn and "99" for an answer no page can name.
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("5")]
        [InlineData("99")]
        [InlineData("googlesearch")]
        [InlineData("Twitter")]
        [InlineData("NotSaid")]
        public void AnythingElseIsNotSaid(string word)
        {
            Assert.Equal(HeardAbout.NotSaid, HeardAboutAnswers.Read(word));
        }
    }
}
