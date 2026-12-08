namespace DenidimWeb.Web.Tests
{
    using System.Collections.Generic;

    using DenidimWeb.Services.Messaging;

    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;

    using Xunit;

    // Which email sender the full-stack tests run with.
    public class EmailSenderWebTests : IClassFixture<SqliteWebApplicationFactory>
    {
        private readonly SqliteWebApplicationFactory server;

        public EmailSenderWebTests(SqliteWebApplicationFactory server)
        {
            this.server = server;
        }

        // The tests run as Development, which reads the developer's user secrets. A Brevo key
        // kept there for trying the forms by hand would otherwise turn every form a test sends
        // into a real email, to the business and to an address at example.com.
        [Fact]
        public void WithABrevoKeySetTheTestsStillSendNoEmail()
        {
            using WebApplicationFactory<Program> site = this.server.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration(
                (context, configuration) => configuration.AddInMemoryCollection(
                    new Dictionary<string, string> { ["Brevo:ApiKey"] = "a-key-kept-in-the-user-secrets" })));

            Assert.Same(this.server.Emails, site.Services.GetRequiredService<IEmailSender>());
        }
    }
}
