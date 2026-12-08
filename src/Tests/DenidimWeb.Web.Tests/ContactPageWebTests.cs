namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Web.Services.Forms;
    using DenidimWeb.Web.ViewModels.Validation;

    using Microsoft.AspNetCore.Mvc.Testing;

    using Xunit;

    // The contact form as a visitor sends it, through the whole site (FormPages). Each test
    // writes from an address of its own, so that what one test saved and sent is not counted by
    // another.
    public class ContactPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/contact";

        private const string Thanks = "Your message has arrived.";

        private readonly SqliteWebApplicationFactory server;

        public ContactPageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        [Fact]
        public async Task ThePageOpensWithItsHeadingItsTrailAndItsForm()
        {
            HttpResponseMessage response = await this.server.CreateClient().GetAsync(Address);
            var page = await FormPages.PageOf(response);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Contact - " + GlobalConstants.SystemName + "</title>", page);
            Assert.Contains("<h1>Get in touch.</h1>", page);
            Assert.Contains("aria-current=\"page\">Contact<", page);
            Assert.Contains("href=\"mailto:" + GlobalConstants.ContactEmail + "\"", PageParts.Of(page, "main"));
            Assert.Contains("href=\"tel:" + GlobalConstants.ContactPhoneNumber + "\"", PageParts.Of(page, "main"));
            Assert.DoesNotContain(Thanks, page);
        }

        // Rule 9 of the forms: a phone shows the right keyboard and offers the visitor's own
        // name, address and number. Rule 4: the browser checks by the rules of the server, read
        // from these attributes by forms.js. An attribute built on a pattern has to write its
        // pattern here, or the browser would let through what the server refuses.
        [Fact]
        public async Task EachFieldAsksForTheRightKeyboardAndCarriesTheRulesOfTheServer()
        {
            var page = await FormPages.PageOf(await this.server.CreateClient().GetAsync(Address));

            var name = FormPages.FieldOf(page, "Form_Name");
            Assert.Contains("autocomplete=\"name\"", name);
            Assert.Contains("data-val-required=\"" + EnquiryRules.NameRequiredMessage + "\"", name);
            Assert.Contains("data-val-regex-pattern=\"" + PersonNameAttribute.NamePattern + "\"", name);

            var email = FormPages.FieldOf(page, "Form_Email");
            Assert.Contains("type=\"email\"", email);
            Assert.Contains("inputmode=\"email\"", email);
            Assert.Contains("autocomplete=\"email\"", email);
            Assert.Contains("aria-describedby=\"email-hint Form_Email-error\"", email);
            Assert.Contains("data-val-regex-pattern=\"" + StrictEmailAttribute.EmailPattern + "\"", email);

            var phone = FormPages.FieldOf(page, "Form_Phone");
            Assert.Contains("type=\"tel\"", phone);
            Assert.Contains("inputmode=\"tel\"", phone);
            Assert.Contains("autocomplete=\"tel\"", phone);
            Assert.Contains("data-val-regex-pattern=\"" + UkPhoneAttribute.PhonePattern + "\"", phone);
            Assert.DoesNotContain("data-val-required", phone);

            // The browser's own bubbles would stand over the messages forms.js writes.
            Assert.Matches("<form[^>]*novalidate", page);
        }

        // Rules 7 and 11 of the forms: what was typed comes back, each message stands under its
        // field and is tied to it for a screen reader, and nothing is saved or sent.
        [Fact]
        public async Task AFormSentWrongComesBackAsTypedWithEachMessageUnderItsField()
        {
            Dictionary<string, string> fields = Valid("wrong@example");
            fields["Form.Phone"] = "12345";
            fields["Form.Message"] = string.Empty;
            fields["Form.HeardAbout"] = "Recommended";

            HttpResponseMessage response = await FormPages.PostAsync(this.server.CreateClient(), Address, fields);
            var page = await FormPages.PageOf(response);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.DoesNotContain(Thanks, page);
            Assert.Contains("value=\"Sam Taylor\"", FormPages.FieldOf(page, "Form_Name"));
            Assert.Contains("value=\"wrong@example\"", FormPages.FieldOf(page, "Form_Email"));
            Assert.Contains("value=\"12345\"", FormPages.FieldOf(page, "Form_Phone"));
            Assert.Contains("<option value=\"Recommended\" selected=\"selected\">", page);
            FormPages.AssertWrong(page, "Form_Email", EnquiryRules.EmailShapeMessage);
            FormPages.AssertWrong(page, "Form_Phone", EnquiryRules.PhoneShapeMessage);
            FormPages.AssertWrong(page, "Form_Message", EnquiryRules.MessageRequiredMessage);
            Assert.DoesNotContain("aria-invalid", FormPages.FieldOf(page, "Form_Name"));
            Assert.Equal(0, FormPages.RowsFrom(this.server, "wrong@example"));
            Assert.DoesNotContain(this.server.Emails.Sent, e => e.To == "wrong@example" || e.ReplyTo == "wrong@example");
        }

        // Rule 8 of the forms: a form that is right is answered with a redirect to the page,
        // opened at the thanks, and the enquiry is saved once and emailed twice: to the business
        // and to the visitor.
        [Fact]
        public async Task AFormSentRightIsSavedEmailedAndThankedAfterARedirect()
        {
            HttpClient client = this.server.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            HttpResponseMessage sent = await FormPages.PostAsync(client, Address, Valid("right@example.com"));
            var page = await FormPages.PageOf(await client.GetAsync(sent.Headers.Location));

            Assert.Equal(HttpStatusCode.Redirect, sent.StatusCode);
            Assert.Equal(Address + "#form", sent.Headers.Location.OriginalString);
            Assert.Contains(Thanks, page);
            Assert.DoesNotContain("name=\"Form.Name\"", page);
            Assert.Equal(1, FormPages.RowsFrom(this.server, "right@example.com"));
            Assert.Single(this.server.Emails.Sent, e => e.To == GlobalConstants.ContactEmail && e.ReplyTo == "right@example.com");
            Assert.Single(this.server.Emails.Sent, e => e.To == "right@example.com");
        }

        // A program fills in every field, the hidden one too. It is thanked like a person, so it
        // learns nothing, and nothing it sent is saved or emailed.
        [Fact]
        public async Task AFormWithTheHiddenFieldFilledInIsThankedAndNothingIsSaved()
        {
            Dictionary<string, string> fields = Valid("program@example.com");
            fields[FormGuard.HoneypotFieldName] = "filled in";

            var page = await FormPages.PageOf(await FormPages.PostAsync(this.server.CreateClient(), Address, fields));

            Assert.Contains(Thanks, page);
            Assert.Equal(0, FormPages.RowsFrom(this.server, "program@example.com"));
            Assert.DoesNotContain(this.server.Emails.Sent, e => e.To == "program@example.com" || e.ReplyTo == "program@example.com");
        }

        private static Dictionary<string, string> Valid(string email)
        {
            return new Dictionary<string, string>
            {
                ["Form.Name"] = "Sam Taylor",
                ["Form.Email"] = email,
                ["Form.Phone"] = "07700 900123",
                ["Form.Message"] = "How long does a website take?",
                ["Form.HeardAbout"] = string.Empty,
            };
        }
    }
}
