namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Web.Services.Forms;
    using DenidimWeb.Web.ViewModels.Validation;

    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // The form that asks for a free homepage concept as a visitor sends it, through the whole
    // site (FormPages). Each test writes from an address of its own, so that what one test saved
    // and sent is not counted by another.
    public class ConceptPageWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private const string Address = "/free-homepage-design";

        private const string Thanks = "Your answers have arrived.";

        // The pound sign by its number: typed as the sign, a wrong file encoding would damage
        // it here and in the code alike, and the two would still match.
        private const char Pound = (char)163;

        private readonly SqliteWebApplicationFactory server;

        public ConceptPageWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // The title is the search the page is written on, with nothing after it. The head says
        // what a finished website costs, and the page ends with the way to the contact page, not
        // with the call that leads here.
        [Fact]
        public async Task ThePageOpensWithItsHeadingItsTrailThePriceAndItsForm()
        {
            HttpResponseMessage response = await this.server.CreateClient().GetAsync(Address);
            var page = await FormPages.PageOf(response);
            var main = PageParts.Of(page, "main");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("<title>[DEVELOPMENT] Free Website Mockup in 24 Hours, Before You Pay</title>", page);
            Assert.Contains("<h1><span>A free website mockup.</span> <span>See your homepage before you pay.</span></h1>", page);
            Assert.Contains("aria-current=\"page\">Free homepage concept<", page);
            Assert.Contains("A finished website is <span class=\"price\">from " + Pound + "750</span>, paid once.", main);
            Assert.Contains("it is from " + Pound + "750, paid once and yours to own.", main);
            Assert.Contains("href=\"" + SiteAddresses.Contact + "\">Get in touch.</a>", main);
            Assert.DoesNotContain("class=\"call\"", page);
            Assert.DoesNotContain(Thanks, page);
        }

        // Rule 9 of the forms: a phone shows the right keyboard and offers the visitor's own
        // name, address and number. Rule 4: the browser checks by the rules of the server, read
        // from these attributes by forms.js.
        [Fact]
        public async Task EachFieldAsksForTheRightKeyboardAndCarriesTheRulesOfTheServer()
        {
            var page = await FormPages.PageOf(await this.server.CreateClient().GetAsync(Address));

            var business = FormPages.FieldOf(page, "Form_BusinessName");
            Assert.Contains("autocomplete=\"organization\"", business);
            Assert.Contains("data-val-required=\"" + EnquiryRules.BusinessNameRequiredMessage + "\"", business);

            var trade = FormPages.FieldOf(page, "Form_Trade");
            Assert.Contains("aria-describedby=\"trade-hint Form_Trade-error\"", trade);
            Assert.Contains("data-val-required=\"" + EnquiryRules.TradeRequiredMessage + "\"", trade);

            Assert.DoesNotContain("data-val-required", FormPages.FieldOf(page, "Form_CurrentWebsite"));
            Assert.Contains("data-val-regex-pattern=\"" + PersonNameAttribute.NamePattern + "\"", FormPages.FieldOf(page, "Form_Name"));

            var email = FormPages.FieldOf(page, "Form_Email");
            Assert.Contains("type=\"email\"", email);
            Assert.Contains("autocomplete=\"email\"", email);
            Assert.Contains("data-val-regex-pattern=\"" + StrictEmailAttribute.EmailPattern + "\"", email);

            var phone = FormPages.FieldOf(page, "Form_Phone");
            Assert.Contains("type=\"tel\"", phone);
            Assert.Contains("data-val-regex-pattern=\"" + UkPhoneAttribute.PhonePattern + "\"", phone);
            Assert.DoesNotContain("data-val-required", phone);

            Assert.DoesNotContain("data-val-required", FormPages.FieldOf(page, "Form_Message"));
            Assert.Matches("<form[^>]*novalidate", page);
        }

        // Rule 13 of the forms: the drawing beside the form stands with its own words and asks
        // no script. The two fields that write into it name its lines, and the script that
        // writes is loaded by this page.
        [Fact]
        public async Task TheDrawingStandsWithItsOwnWordsAndTheTwoFieldsNameItsLines()
        {
            var page = await FormPages.PageOf(await this.server.CreateClient().GetAsync(Address));

            Assert.Matches("<text [^>]*id=\"concept-drawing-name\"[^>]*>Your business</text>", page);
            Assert.Matches("<text [^>]*id=\"concept-drawing-trade\"[^>]*>What you do, and where</text>", page);
            Assert.Contains("data-writes=\"concept-drawing-name\"", FormPages.FieldOf(page, "Form_BusinessName"));
            Assert.Contains("data-writes=\"concept-drawing-trade\"", FormPages.FieldOf(page, "Form_Trade"));
            Assert.Contains("src=\"/js/concept.js?v=", page);
        }

        // Rules 7 and 11 of the forms: a concept sent with no business name comes back as typed,
        // with the message under the field, and nothing is saved or sent.
        [Fact]
        public async Task AConceptSentWithNoBusinessNameComesBackWithItsMessage()
        {
            Dictionary<string, string> fields = Valid("wrong@example.com");
            fields["Form.BusinessName"] = string.Empty;
            fields["Form.HeardAbout"] = "GoogleMaps";

            HttpResponseMessage response = await FormPages.PostAsync(this.server.CreateClient(), Address, fields);
            var page = await FormPages.PageOf(response);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.DoesNotContain(Thanks, page);
            FormPages.AssertWrong(page, "Form_BusinessName", EnquiryRules.BusinessNameRequiredMessage);
            Assert.Contains("value=\"A plumber in Epsom\"", FormPages.FieldOf(page, "Form_Trade"));
            Assert.Contains("value=\"Sam Taylor\"", FormPages.FieldOf(page, "Form_Name"));
            Assert.Contains("<option value=\"GoogleMaps\" selected=\"selected\">", page);
            Assert.DoesNotContain("aria-invalid", FormPages.FieldOf(page, "Form_Trade"));
            Assert.Equal(0, FormPages.RowsFrom(this.server, "wrong@example.com"));
            Assert.DoesNotContain(this.server.Emails.Sent, e => e.To == "wrong@example.com" || e.ReplyTo == "wrong@example.com");
        }

        // Rule 8 of the forms: a concept that is right is answered with a redirect to the page,
        // opened at the thanks, and is saved once, as a concept, and emailed twice. The first
        // point of "How it goes" is then done.
        [Fact]
        public async Task AConceptSentRightIsSavedEmailedAndThankedAfterARedirect()
        {
            HttpClient client = this.server.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            HttpResponseMessage sent = await FormPages.PostAsync(client, Address, Valid("right@example.com"));
            var page = await FormPages.PageOf(await client.GetAsync(sent.Headers.Location));

            Assert.Equal(HttpStatusCode.Redirect, sent.StatusCode);
            Assert.Equal(Address + "#form", sent.Headers.Location.OriginalString);
            Assert.Contains(Thanks, page);
            Assert.Contains("href=\"" + SiteAddresses.Work + "\">While you wait", page);
            Assert.Contains("<li class=\"is-done\"><strong>You send three answers</strong>", page);
            Assert.DoesNotContain("name=\"Form.BusinessName\"", page);
            Assert.Equal(EnquiryKind.HomepageConcept, this.KindOf("right@example.com"));
            Assert.Single(this.server.Emails.Sent, e => e.To == GlobalConstants.ContactEmail && e.ReplyTo == "right@example.com");
            Assert.Single(this.server.Emails.Sent, e => e.To == "right@example.com");
        }

        // A program fills in every field, the hidden one too. It is thanked like a person, so it
        // learns nothing, and nothing it sent is saved or emailed.
        [Fact]
        public async Task AConceptWithTheHiddenFieldFilledInIsThankedAndNothingIsSaved()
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
                ["Form.BusinessName"] = "Bluebell Plumbing",
                ["Form.Trade"] = "A plumber in Epsom",
                ["Form.CurrentWebsite"] = string.Empty,
                ["Form.Name"] = "Sam Taylor",
                ["Form.Email"] = email,
                ["Form.Phone"] = string.Empty,
                ["Form.Message"] = string.Empty,
                ["Form.HeardAbout"] = string.Empty,
            };
        }

        // The one enquiry saved from the address, which has to be there.
        private EnquiryKind KindOf(string email)
        {
            using IServiceScope scope = this.server.Services.CreateScope();
            ApplicationDbContext database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return database.Enquiries.Single(x => x.Email == email).Kind;
        }
    }
}
