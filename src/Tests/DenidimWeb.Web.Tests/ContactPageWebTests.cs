namespace DenidimWeb.Web.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;
    using DenidimWeb.Web.Services.Forms;
    using DenidimWeb.Web.ViewModels.Validation;

    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The contact form as a visitor sends it, through the whole site. Each test writes from an
    // address of its own, so that what one test saved and sent is not counted by another.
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
            var page = await PageOf(response);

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
            var page = await PageOf(await this.server.CreateClient().GetAsync(Address));

            var name = FieldOf(page, "Form_Name");
            Assert.Contains("autocomplete=\"name\"", name);
            Assert.Contains("data-val-required=\"" + EnquiryRules.NameRequiredMessage + "\"", name);
            Assert.Contains("data-val-regex-pattern=\"" + PersonNameAttribute.NamePattern + "\"", name);

            var email = FieldOf(page, "Form_Email");
            Assert.Contains("type=\"email\"", email);
            Assert.Contains("inputmode=\"email\"", email);
            Assert.Contains("autocomplete=\"email\"", email);
            Assert.Contains("aria-describedby=\"email-hint Form_Email-error\"", email);
            Assert.Contains("data-val-regex-pattern=\"" + StrictEmailAttribute.EmailPattern + "\"", email);

            var phone = FieldOf(page, "Form_Phone");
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

            HttpResponseMessage response = await PostFormAsync(this.server.CreateClient(), fields);
            var page = await PageOf(response);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.DoesNotContain(Thanks, page);
            Assert.Contains("value=\"Sam Taylor\"", FieldOf(page, "Form_Name"));
            Assert.Contains("value=\"wrong@example\"", FieldOf(page, "Form_Email"));
            Assert.Contains("value=\"12345\"", FieldOf(page, "Form_Phone"));
            Assert.Contains("<option value=\"Recommended\" selected=\"selected\">", page);
            AssertWrong(page, "Form_Email", EnquiryRules.EmailShapeMessage);
            AssertWrong(page, "Form_Phone", EnquiryRules.PhoneShapeMessage);
            AssertWrong(page, "Form_Message", EnquiryRules.MessageRequiredMessage);
            Assert.DoesNotContain("aria-invalid", FieldOf(page, "Form_Name"));
            Assert.Equal(0, this.RowsFrom("wrong@example"));
            Assert.DoesNotContain(this.server.Emails.Sent, e => e.To == "wrong@example" || e.ReplyTo == "wrong@example");
        }

        // Rule 8 of the forms: a form that is right is answered with a redirect to the page,
        // opened at the thanks, and the enquiry is saved once and emailed twice: to the business
        // and to the visitor.
        [Fact]
        public async Task AFormSentRightIsSavedEmailedAndThankedAfterARedirect()
        {
            HttpClient client = this.server.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            HttpResponseMessage sent = await PostFormAsync(client, Valid("right@example.com"));
            var page = await PageOf(await client.GetAsync(sent.Headers.Location));

            Assert.Equal(HttpStatusCode.Redirect, sent.StatusCode);
            Assert.Equal(Address + "#form", sent.Headers.Location.OriginalString);
            Assert.Contains(Thanks, page);
            Assert.DoesNotContain("name=\"Form.Name\"", page);
            Assert.Equal(1, this.RowsFrom("right@example.com"));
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

            var page = await PageOf(await PostFormAsync(this.server.CreateClient(), fields));

            Assert.Contains(Thanks, page);
            Assert.Equal(0, this.RowsFrom("program@example.com"));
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

        // The form's hidden fields (the antiforgery token and the stamp among them) as a browser
        // sends them back, with the given fields on top.
        private static async Task<HttpResponseMessage> PostFormAsync(HttpClient client, Dictionary<string, string> fields)
        {
            Dictionary<string, string> form = HiddenFieldsOf(await (await client.GetAsync(Address)).Content.ReadAsStringAsync());
            Assert.Contains("__RequestVerificationToken", form.Keys);
            foreach (KeyValuePair<string, string> field in fields)
            {
                form[field.Key] = field.Value;
            }

            return await client.PostAsync(Address, new FormUrlEncodedContent(form));
        }

        private static Dictionary<string, string> HiddenFieldsOf(string page)
        {
            var hidden = new Dictionary<string, string>();
            foreach (Match input in Regex.Matches(page, "<input[^>]*type=\"hidden\"[^>]*>"))
            {
                var name = Regex.Match(input.Value, "\\sname=\"([^\"]+)\"").Groups[1].Value;
                if (name.Length > 0)
                {
                    hidden[name] = WebUtility.HtmlDecode(Regex.Match(input.Value, "\\svalue=\"([^\"]*)\"").Groups[1].Value);
                }
            }

            return hidden;
        }

        // The page as a person reads it: Razor writes an apostrophe and some signs by their
        // numbers.
        private static async Task<string> PageOf(HttpResponseMessage response)
        {
            return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        }

        private static string FieldOf(string page, string id)
        {
            return Regex.Match(page, "<(input|select|textarea)[^>]*\\sid=\"" + id + "\"[^>]*>").Value;
        }

        // The field is marked wrong and names its message, and the message stands under it.
        private static void AssertWrong(string page, string id, string message)
        {
            var field = FieldOf(page, id);
            Assert.Contains("aria-invalid=\"true\"", field);
            Assert.Contains(id + "-error", field);
            Assert.Matches("id=\"" + id + "-error\"[^>]*>" + Regex.Escape(message) + "<", page);
        }

        private int RowsFrom(string email)
        {
            using IServiceScope scope = this.server.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return database.Enquiries.Count(x => x.Email == email);
        }
    }
}
