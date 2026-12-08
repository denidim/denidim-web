namespace DenidimWeb.Services.Data.Emails
{
    using System;
    using System.Text;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Data.Models;
    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Services.Messaging;

    using Microsoft.Extensions.Logging;

    // Every word of the emails a sent form brings. They are plain on purpose: paragraphs and one
    // list of rows, no picture. EnquiriesService decides when they go: after the enquiry is
    // saved, never before.
    public class EnquiryEmails : IEnquiryEmails
    {
        // The name a notice shows in the business's inbox, so that it stands apart from the
        // emails people write to the business themselves.
        private const string WebsiteFromName = GlobalConstants.SystemName + " website";

        private readonly IEmailSender emailSender;
        private readonly ILogger<EnquiryEmails> logger;

        public EnquiryEmails(IEmailSender emailSender, ILogger<EnquiryEmails> logger)
        {
            this.emailSender = emailSender;
            this.logger = logger;
        }

        // To the business's own address, so that an enquiry is seen without anyone opening the
        // admin panel. Its Reply goes to the visitor, and everything they typed is encoded before
        // it enters the HTML.
        public Task<bool> NoticeToTheBusinessAsync(Enquiry enquiry)
        {
            if (enquiry == null)
            {
                throw new ArgumentNullException(nameof(enquiry));
            }

            var name = EmailText.Encode(enquiry.Name);
            var rows = new StringBuilder();
            string subject;
            string body;

            if (enquiry.Kind == EnquiryKind.HomepageConcept)
            {
                subject = "Homepage concept: " + EmailText.OneLine(enquiry.BusinessName);

                rows.Append(Row("Business", EmailText.Encode(enquiry.BusinessName)))
                    .Append(Row("What it does, and where", EmailText.Encode(enquiry.Trade)))
                    .Append(Row("Website now", enquiry.CurrentWebsite == null ? "None given" : EmailText.Encode(enquiry.CurrentWebsite)));
                AppendVisitorRows(rows, enquiry);

                // The message may stay empty on this form, and then it has no heading either.
                var anythingElse = enquiry.Message == null
                    ? string.Empty
                    : Paragraph("<strong>Anything we should know</strong><br />" + EmailText.EncodeLines(enquiry.Message));

                body = Paragraph("A request for a free homepage concept has arrived. The 24 hours run from this email.")
                    + Rows(rows)
                    + anythingElse;
            }
            else
            {
                subject = "Enquiry: " + EmailText.OneLine(enquiry.Name);

                AppendVisitorRows(rows, enquiry);

                body = Paragraph("A message has arrived through the contact form.")
                    + Rows(rows)
                    + Paragraph(EmailText.EncodeLines(enquiry.Message));
            }

            body += Paragraph($"Press Reply to answer {name}.");

            return this.TrySendAsync(
                enquiry,
                "notice to the business",
                WebsiteFromName,
                GlobalConstants.ContactEmail,
                subject,
                body,
                replyTo: enquiry.Email);
        }

        // To the address the visitor gave. It repeats nothing they typed, not even their name:
        // anyone can type any address into a public form, and an email that echoed the form back
        // would let a stranger be sent whatever a program chose, from the business's own address.
        public Task<bool> AcknowledgementToTheSenderAsync(Enquiry enquiry)
        {
            if (enquiry == null)
            {
                throw new ArgumentNullException(nameof(enquiry));
            }

            string subject;
            string body;

            if (enquiry.Kind == EnquiryKind.HomepageConcept)
            {
                subject = "We have your request for a free homepage design";
                body = Paragraph("Hello,")
                    + Paragraph($"Thank you for asking {GlobalConstants.SystemName} for a free homepage design. Your answers have arrived.")
                    + Paragraph("Your homepage will reach this address within 24 hours.")
                    + Paragraph("If you want to add anything, reply to this email.")
                    + Paragraph("If you did not ask for this, reply and say so, and we will send nothing more.");
            }
            else
            {
                subject = "We have your message";
                body = Paragraph("Hello,")
                    + Paragraph($"Thank you for writing to {GlobalConstants.SystemName}. Your message has arrived, and we reply within one working day.")
                    + Paragraph("If you did not write to us, you can ignore this email.");
            }

            body += Signature();

            return this.TrySendAsync(
                enquiry,
                "acknowledgement to the sender",
                GlobalConstants.SystemName,
                enquiry.Email,
                subject,
                body);
        }

        // The rows both forms ask for, after the concept's own.
        private static void AppendVisitorRows(StringBuilder rows, Enquiry enquiry)
        {
            var email = EmailText.Encode(enquiry.Email);

            // A phone number may stay empty, and a link to nowhere is worse than a plain word.
            var phone = enquiry.Phone == null
                ? "Not given"
                : Link("tel:" + EmailText.PhoneLink(enquiry.Phone), EmailText.Encode(enquiry.Phone));

            rows.Append(Row("Name", EmailText.Encode(enquiry.Name)))
                .Append(Row("Email", Link("mailto:" + email, email)))
                .Append(Row("Phone", phone))
                .Append(Row("Heard about us", HeardAboutAnswers.LineOf(enquiry.HeardAbout) ?? "Not said"));
        }

        // The business's name and its three ways in, at the foot of an email to a visitor.
        private static string Signature()
        {
            var site = new Uri(GlobalConstants.SiteUrl).Host;

            return Paragraph(
                GlobalConstants.SystemName + "<br />"
                + Link("mailto:" + GlobalConstants.ContactEmail, GlobalConstants.ContactEmail)
                + " &#183; "
                + Link("tel:" + GlobalConstants.ContactPhoneNumber, GlobalConstants.ContactPhoneText)
                + " &#183; "
                + Link(GlobalConstants.SiteUrl, site));
        }

        // The parts below take HTML that is ready: whatever was typed is encoded before it
        // reaches them.
        private static string Document(string body)
        {
            return "<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"></head>"
                + "<body style=\"font-family: Arial, Helvetica, sans-serif; font-size: 15px; line-height: 1.5; color: #1a1a1a;\">"
                + body
                + "</body></html>";
        }

        private static string Paragraph(string html)
        {
            return "<p style=\"margin: 0 0 16px;\">" + html + "</p>";
        }

        private static string Rows(StringBuilder rows)
        {
            return "<table cellpadding=\"0\" cellspacing=\"0\" style=\"margin: 0 0 16px; border-collapse: collapse;\">"
                + rows
                + "</table>";
        }

        private static string Row(string label, string html)
        {
            return "<tr><td style=\"padding: 4px 16px 4px 0; color: #555555; vertical-align: top;\">" + label + "</td>"
                + "<td style=\"padding: 4px 0; vertical-align: top;\">" + html + "</td></tr>";
        }

        private static string Link(string href, string html)
        {
            return $"<a href=\"{href}\">{html}</a>";
        }

        // Sends one email and says whether it went. A send that fails is logged and does not
        // throw: the enquiry is in the database either way, and an error page at that point
        // would tell the visitor their form was lost when it was not.
        private async Task<bool> TrySendAsync(
            Enquiry enquiry,
            string kind,
            string fromName,
            string to,
            string subject,
            string body,
            string replyTo = null)
        {
            try
            {
                await this.emailSender.SendEmailAsync(GlobalConstants.ContactEmail, fromName, to, subject, Document(body), replyTo: replyTo);
                return true;
            }
            catch (Exception ex)
            {
                // The failure itself stays out of the log: an email service's answer can quote
                // the address it refused, and nothing a visitor typed is logged. The enquiry's
                // number finds the rest in the database, and the type of the failure says
                // whether the service refused the email or could not be reached.
                this.logger.LogError(
                    "Email not sent: the {EmailKind} of enquiry {EnquiryId} ({FailureType})",
                    kind,
                    enquiry.Id,
                    ex.GetType().Name);

                return false;
            }
        }
    }
}
