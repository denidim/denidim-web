using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateServiceTitlesToPriceMark : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The titles and descriptions of the services name the price by its mark, so that a
            // price changed later reaches them too. A database seeded before the marks still
            // holds the price as a number. Each row is found by its slug; on a new database
            // there is none yet, nothing is found, and the seeding adds the services with these
            // same texts. The texts are written out here, not read from the seeder, so that
            // this migration does the same thing whenever it runs.
            UpdateTitle(
                migrationBuilder,
                "small-business-website",
                "Small Business Website {price}, Pay Once and Own It",
                "A custom website of up to 6 pages for a small UK firm, {price}. We write the texts, it works on a phone, and the code, domain and content are yours.");
            UpdateTitle(
                migrationBuilder,
                "website-with-booking-and-quotes",
                "Website with Online Booking and a Quote Calculator {price}",
                "A website where your customers book a free hour or get a price online, {price}. Up to 15 pages, and a panel where you see every booking.");
            UpdateTitle(
                migrationBuilder,
                "online-shop",
                "Online Shop for a Small Business {price}",
                "An online shop with a catalogue, a basket and card payment, {price}. We enter your first 20 products and you run the rest from your own panel.");
            UpdateTitle(
                migrationBuilder,
                "bespoke-booking-system",
                "Bespoke Booking and Job Systems {price}",
                "Booking, orders, invoices and reports in one program built around the way your firm works, {price}. A fixed price in writing before we start.");
            UpdateTitle(
                migrationBuilder,
                "google-business-profile-setup",
                "Google Business Profile Set-up, {price}",
                "Your Google Business Profile made or tidied, up to three email addresses on your own domain, and three legal pages, for {price}. Every account in your name.");
            UpdateTitle(
                migrationBuilder,
                "website-support",
                "Website Support Packages {price} a Month",
                "Hosting, backups, updates, monitoring and small changes done within two working days, {price} a month. Stop with 30 days' notice and the site stays yours.");
            UpdateTitle(
                migrationBuilder,
                "local-seo",
                "Local SEO for Trades and Local Firms, {price} a Month",
                "Local SEO for one town and the towns next to it, {price} a month with no set-up fee. A report every month: times shown on Google, clicks and calls.");
            UpdateTitle(
                migrationBuilder,
                "social-media-management",
                "Social Media for Local Firms, {price} a Month",
                "8 posts a month on Facebook and Instagram, each with a picture and text you approve first, and a calendar for your local groups. {price} a month.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Nothing to undo: with the marks the pages read the same as with the numbers.
        }

        private static void UpdateTitle(MigrationBuilder migrationBuilder, string slug, string title, string description)
        {
            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Slug",
                keyValue: slug,
                columns: new[] { "MetaTitle", "MetaDescription" },
                values: new object[] { title, description });
        }
    }
}
