namespace DenidimWeb.Services.Data.Tests
{
    using System.Linq;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Emails;

    using Microsoft.Extensions.Logging;

    using Xunit;

    // The two emails a sent form brings: the notice to the business and the acknowledgement to
    // the visitor.
    public class EnquiryEmailsTests
    {
        private readonly FakeEmailSender sender = new FakeEmailSender();
        private readonly RecordingLogger<EnquiryEmails> log = new RecordingLogger<EnquiryEmails>();

        [Fact]
        public async Task TheNoticeOfAConceptCarriesEveryAnswerAndItsReplyGoesToTheVisitor()
        {
            Assert.True(await this.Emails().NoticeToTheBusinessAsync(Concept()));

            FakeEmailSender.SentEmail notice = Assert.Single(this.sender.Sent);
            Assert.Equal(GlobalConstants.ContactEmail, notice.From);
            Assert.Equal("Denidim Web Services website", notice.FromName);
            Assert.Equal(GlobalConstants.ContactEmail, notice.To);
            Assert.Equal("ada@example.com", notice.ReplyTo);
            Assert.Equal("Homepage concept: Example Garage", notice.Subject);

            Assert.Contains("The 24 hours run from this email.", notice.HtmlContent);
            Assert.Contains("Example Garage", notice.HtmlContent);
            Assert.Contains("Car repairs in Sutton", notice.HtmlContent);
            Assert.Contains("garage.example", notice.HtmlContent);
            Assert.Contains("Ada Example", notice.HtmlContent);
            Assert.Contains("<a href=\"mailto:ada@example.com\">ada@example.com</a>", notice.HtmlContent);
            Assert.Contains("<a href=\"tel:07700900123\">07700 900123</a>", notice.HtmlContent);
            Assert.Contains("Google Maps", notice.HtmlContent);
            Assert.Contains("Anything we should know", notice.HtmlContent);
            Assert.Contains("We would like it in green.<br />And quick.", notice.HtmlContent);
            Assert.Contains("Press Reply to answer Ada Example.", notice.HtmlContent);
        }

        [Fact]
        public async Task TheNoticeOfAContactCarriesTheMessageAndItsReplyGoesToTheVisitor()
        {
            Assert.True(await this.Emails().NoticeToTheBusinessAsync(Contact()));

            FakeEmailSender.SentEmail notice = Assert.Single(this.sender.Sent);
            Assert.Equal(GlobalConstants.ContactEmail, notice.To);
            Assert.Equal("ada@example.com", notice.ReplyTo);
            Assert.Equal("Enquiry: Ada Example", notice.Subject);

            Assert.Contains("A message has arrived through the contact form.", notice.HtmlContent);
            Assert.Contains("How long does a website take?", notice.HtmlContent);
            Assert.Contains("Someone recommended you", notice.HtmlContent);
            Assert.DoesNotContain(">Business</td>", notice.HtmlContent);
        }

        // An empty row would read as a mistake of the email, and a link to no number is worse
        // than a word.
        [Fact]
        public async Task WhatWasLeftEmptyIsSaidInWords()
        {
            Enquiry concept = Concept();
            concept.CurrentWebsite = null;
            concept.Phone = null;
            concept.Message = null;
            concept.HeardAbout = HeardAbout.NotSaid;

            await this.Emails().NoticeToTheBusinessAsync(concept);

            var html = Assert.Single(this.sender.Sent).HtmlContent;
            Assert.Contains("None given", html);
            Assert.Contains("Not given", html);
            Assert.Contains("Not said", html);
            Assert.DoesNotContain("tel:", html);
            Assert.DoesNotContain("Anything we should know", html);
        }

        // Without the encoding, a program could put a link, a picture or a whole fake paragraph
        // into an email the business trusts because it comes from its own site.
        [Fact]
        public async Task WhatWasTypedReachesTheNoticeEncoded()
        {
            Enquiry concept = Concept();
            concept.BusinessName = "<script>alert(1)</script>";
            concept.Trade = "<b>Plumbing</b>";
            concept.CurrentWebsite = "\"><img src=x>";
            concept.Message = "<a href=\"https://bad.example\">Click</a>";

            await this.Emails().NoticeToTheBusinessAsync(concept);

            var html = Assert.Single(this.sender.Sent).HtmlContent;
            Assert.DoesNotContain("<script>", html);
            Assert.DoesNotContain("<b>Plumbing", html);
            Assert.DoesNotContain("<img", html);
            Assert.DoesNotContain("<a href=\"https://bad.example\"", html);
            Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", html);
            Assert.Contains("&lt;b&gt;Plumbing&lt;/b&gt;", html);
        }

        // A subject is one line. A line break a program posted into the business's name stays
        // out of it.
        [Fact]
        public async Task ALineBreakPostedIntoANameDoesNotReachTheSubject()
        {
            Enquiry concept = Concept();
            concept.BusinessName = "Example\r\nGarage\tLtd";

            await this.Emails().NoticeToTheBusinessAsync(concept);

            Assert.Equal("Homepage concept: Example Garage Ltd", Assert.Single(this.sender.Sent).Subject);
        }

        [Theory]
        [InlineData(EnquiryKind.HomepageConcept, "We have your request for a free homepage design", "Your homepage will reach this address within 24 hours.")]
        [InlineData(EnquiryKind.Contact, "We have your message", "Your message has arrived, and we reply within one working day.")]
        public async Task TheAcknowledgementGoesToTheVisitorFromTheBusiness(EnquiryKind kind, string subject, string promise)
        {
            Assert.True(await this.Emails().AcknowledgementToTheSenderAsync(kind == EnquiryKind.Contact ? Contact() : Concept()));

            FakeEmailSender.SentEmail acknowledgement = Assert.Single(this.sender.Sent);
            Assert.Equal(GlobalConstants.ContactEmail, acknowledgement.From);
            Assert.Equal("Denidim Web Services", acknowledgement.FromName);
            Assert.Equal("ada@example.com", acknowledgement.To);
            Assert.Equal(subject, acknowledgement.Subject);
            Assert.Contains(promise, acknowledgement.HtmlContent);

            // A reply reaches the business, which sent it.
            Assert.Null(acknowledgement.ReplyTo);

            // The three ways in, under the business's name.
            Assert.Contains($"<a href=\"mailto:{GlobalConstants.ContactEmail}\">{GlobalConstants.ContactEmail}</a>", acknowledgement.HtmlContent);
            Assert.Contains($"<a href=\"tel:{GlobalConstants.ContactPhoneNumber}\">{GlobalConstants.ContactPhoneText}</a>", acknowledgement.HtmlContent);
            Assert.Contains($"<a href=\"{GlobalConstants.SiteUrl}\">denidimweb.co.uk</a>", acknowledgement.HtmlContent);
        }

        // Anyone can type any address into a public form. An acknowledgement that echoed the form
        // would let a program send a stranger its own words from the business's address.
        [Theory]
        [InlineData(EnquiryKind.HomepageConcept)]
        [InlineData(EnquiryKind.Contact)]
        public async Task TheAcknowledgementRepeatsNothingTheVisitorTyped(EnquiryKind kind)
        {
            Enquiry enquiry = kind == EnquiryKind.Contact ? Contact() : Concept();

            await this.Emails().AcknowledgementToTheSenderAsync(enquiry);

            FakeEmailSender.SentEmail acknowledgement = Assert.Single(this.sender.Sent);
            var typed = new[] { "Ada", "ada@example.com", "Example Garage", "Sutton", "garage.example", "07700", "7946", "green", "website take" };
            foreach (var value in typed)
            {
                Assert.DoesNotContain(value, acknowledgement.HtmlContent);
                Assert.DoesNotContain(value, acknowledgement.Subject);
            }
        }

        // The enquiry is saved before either email is sent, so an email that does not go must
        // not turn into an error page that tells the visitor their form was lost.
        [Fact]
        public async Task AnEmailThatDoesNotGoSaysSoAndThrowsNothing()
        {
            this.sender.Refuses = to => true;
            EnquiryEmails emails = this.Emails();

            Assert.False(await emails.NoticeToTheBusinessAsync(Concept()));
            Assert.False(await emails.AcknowledgementToTheSenderAsync(Concept()));
            Assert.Empty(this.sender.Sent);
        }

        // An email service's answer can quote the address it refused. The log line names the
        // enquiry and the kind of failure, and holds nothing a visitor typed.
        [Fact]
        public async Task AFailureIsLoggedByTheEnquirysNumberAndNotByTheAddress()
        {
            this.sender.Refuses = to => true;

            await this.Emails().AcknowledgementToTheSenderAsync(Concept());

            RecordingLogger<EnquiryEmails>.Entry entry = Assert.Single(this.log.Entries);
            Assert.Equal(LogLevel.Error, entry.Level);
            Assert.Contains("acknowledgement to the sender", entry.Message);
            Assert.Contains("42", entry.Message);
            Assert.Contains("InvalidOperationException", entry.Message);
            Assert.DoesNotContain("ada@example.com", entry.Message);
            Assert.Null(entry.Exception);
        }

        private static Enquiry Concept()
        {
            return new Enquiry
            {
                Id = 42,
                Kind = EnquiryKind.HomepageConcept,
                BusinessName = "Example Garage",
                Trade = "Car repairs in Sutton",
                CurrentWebsite = "garage.example",
                Name = "Ada Example",
                Email = "ada@example.com",
                Phone = "07700 900123",
                Message = "We would like it in green.\r\nAnd quick.",
                HeardAbout = HeardAbout.GoogleMaps,
            };
        }

        private static Enquiry Contact()
        {
            return new Enquiry
            {
                Id = 42,
                Kind = EnquiryKind.Contact,
                Name = "Ada Example",
                Email = "ada@example.com",
                Phone = "020 7946 0958",
                Message = "How long does a website take?",
                HeardAbout = HeardAbout.Recommended,
            };
        }

        private EnquiryEmails Emails()
        {
            return new EnquiryEmails(this.sender, this.log);
        }
    }
}
