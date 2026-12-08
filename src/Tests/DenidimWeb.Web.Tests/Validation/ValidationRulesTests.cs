namespace DenidimWeb.Web.Tests.Validation
{
    using System.ComponentModel.DataAnnotations;

    using DenidimWeb.Web.ViewModels.Validation;

    using Xunit;

    // The shapes a field of a form must have. The browser checks the same patterns (it reads them
    // from the page), so a pattern has to mean the same in .NET and in JavaScript. Every number
    // here is from the ranges Ofcom keeps for made-up numbers, so none is anybody's.
    public class ValidationRulesTests
    {
        [Theory]
        [InlineData("07700 900123")]
        [InlineData("07700900123")]
        [InlineData("07700-900-123")]
        [InlineData("+447700900123")]
        [InlineData("+44 7700 900123")]
        [InlineData("0044 7700 900123")]
        [InlineData("+44 (0)7700 900123")]
        [InlineData("020 7946 0958")]
        [InlineData("+44 20 7946 0958")]
        [InlineData("01632 960123")]
        [InlineData("0113 496 0123")]
        [InlineData("0306 999 0123")]
        [InlineData(" 07700900123 ")]
        public void AUkMobileOrLandlineIsAcceptedHoweverItIsWritten(string phone)
        {
            Assert.True(new UkPhoneAttribute().IsValid(phone));
        }

        [Theory]
        [InlineData("7700900123")]
        [InlineData("0770090012")]
        [InlineData("077009001234")]

        // A freephone and a premium number: a reply to them is either not wanted or costs.
        [InlineData("0808 157 0123")]
        [InlineData("0909 879 0123")]
        [InlineData("+1 202 555 0143")]
        [InlineData("12345")]
        [InlineData("call me")]
        [InlineData("0770090012a")]

        // Digits from another script: \d would have let these through on the server only.
        [InlineData("٠٧٧٠٠٩٠٠١٢٣")]
        public void AnythingButAUkMobileOrLandlineIsRefused(string phone)
        {
            Assert.False(new UkPhoneAttribute().IsValid(phone));
        }

        [Theory]
        [InlineData("Jane")]
        [InlineData("Jane Doe")]
        [InlineData("Mary-Jane O'Neil")]
        [InlineData("D’Arcy")]
        [InlineData("Zoë")]
        [InlineData("François")]
        [InlineData("Łukasz")]
        [InlineData("de la Cruz")]
        [InlineData(" Jane")]
        public void ANameIsLettersWithSpacesHyphensAndApostrophes(string name)
        {
            Assert.True(new PersonNameAttribute().IsValid(name));
        }

        [Theory]
        [InlineData("Jane2")]
        [InlineData("http://spam.example")]
        [InlineData("Jane@Doe")]
        [InlineData("123")]
        [InlineData("-Jane")]
        [InlineData("Jane_Doe")]
        [InlineData("Jane.Doe")]
        public void DigitsSymbolsAndAddressesAreNotAName(string name)
        {
            Assert.False(new PersonNameAttribute().IsValid(name));
        }

        [Theory]
        [InlineData("jane@example.com")]
        [InlineData("jane.doe+work@mail.example.co.uk")]
        [InlineData("j@x.io")]
        public void AnEmailAddressWithAFullDomainIsAccepted(string email)
        {
            Assert.True(new StrictEmailAttribute().IsValid(email));
        }

        [Theory]
        [InlineData("jane@gmail")]
        [InlineData("jane")]
        [InlineData("jane@")]
        [InlineData("@example.com")]
        [InlineData("jane doe@example.com")]
        [InlineData("jane@example.c")]
        [InlineData("jane@@example.com")]
        public void AnEmailAddressThatCannotBeRepliedToIsRefused(string email)
        {
            Assert.False(new StrictEmailAttribute().IsValid(email));
        }

        // Why the forms do not use the framework's own rule: it lets through an address the
        // reply would never reach.
        [Fact]
        public void TheFrameworksOwnEmailRuleAcceptsAnAddressWithNoDomainEnding()
        {
            Assert.True(new EmailAddressAttribute().IsValid("jane@gmail"));
        }

        [Theory]
        [InlineData("We would like a site for our bakery, with a page for each cake.")]
        [InlineData("I like the look of this one: https://www.example.com/a-very-long-address-of-one-page-12345?colour=blue")]
        [InlineData("Three I like: www.a.example www.b.example www.c.example")]
        [InlineData("")]
        [InlineData(null)]
        public void AMessageInTheVisitorsOwnWordsIsAccepted(string message)
        {
            Assert.True(new NotMostlyLinksAttribute().IsValid(message));
        }

        [Theory]
        [InlineData("https://spam.example/buy-now")]
        [InlineData("Hi https://spam.example")]
        [InlineData("Lots of useful links for you: http://a.example http://b.example http://c.example http://d.example")]
        [InlineData("WWW.SPAM.EXAMPLE")]
        public void AMessageThatIsLinksAndLittleElseIsRefused(string message)
        {
            Assert.False(new NotMostlyLinksAttribute().IsValid(message));
        }
    }
}
