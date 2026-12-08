namespace DenidimWeb.Services.Data.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Services.Messaging;

    // Stands in for Brevo in the service tests: it sends nothing and keeps what it was given.
    // Told to refuse an address, it fails the way Brevo does, with an error that quotes it.
    internal sealed class FakeEmailSender : IEmailSender
    {
        public List<SentEmail> Sent { get; } = new List<SentEmail>();

        // The addresses it refuses: none, unless a test says otherwise.
        public Func<string, bool> Refuses { get; set; } = to => false;

        public Task SendEmailAsync(
            string from,
            string fromName,
            string to,
            string subject,
            string htmlContent,
            IEnumerable<EmailAttachment> attachments = null,
            string replyTo = null)
        {
            if (this.Refuses(to))
            {
                throw new InvalidOperationException($"The email service refused {to}.");
            }

            this.Sent.Add(new SentEmail(from, fromName, to, subject, htmlContent, replyTo));
            return Task.CompletedTask;
        }

        public record SentEmail(string From, string FromName, string To, string Subject, string HtmlContent, string ReplyTo);
    }
}
