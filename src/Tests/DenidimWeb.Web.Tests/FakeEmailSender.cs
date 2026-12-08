namespace DenidimWeb.Web.Tests
{
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Services.Messaging;

    // Stands in for Brevo in the full-stack tests: it sends nothing and keeps what the site
    // would have sent, so a test can read it.
    public class FakeEmailSender : IEmailSender
    {
        public ConcurrentQueue<SentEmail> Sent { get; } = new ConcurrentQueue<SentEmail>();

        public Task SendEmailAsync(
            string from,
            string fromName,
            string to,
            string subject,
            string htmlContent,
            IEnumerable<EmailAttachment> attachments = null,
            string replyTo = null)
        {
            this.Sent.Enqueue(new SentEmail(from, fromName, to, subject, htmlContent, replyTo));
            return Task.CompletedTask;
        }

        public record SentEmail(string From, string FromName, string To, string Subject, string HtmlContent, string ReplyTo);
    }
}
