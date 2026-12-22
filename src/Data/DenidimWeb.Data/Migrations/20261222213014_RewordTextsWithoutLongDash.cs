using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class RewordTextsWithoutLongDash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seven answers and one point of the page for Surrey were written with a long dash,
            // which no text of the site carries any more. The seeder never writes over a row
            // that is there, so a database seeded before this still holds the old sentences.
            // Each row is found by its key; on a new database there is none yet, nothing is
            // found, and the seeding adds the rows with these same texts. The texts are written
            // out here, not read from the seeder, so that this migration does the same thing
            // whenever it runs.
            UpdateAnswer(
                migrationBuilder,
                "free-concept",
                "Yes. You answer three short questions, we design your homepage and email it to you within 24 hours. If you like it, we agree the full site in writing. If it is not for you, that is the end of it. No pushy calls and no invoice.");
            UpdateAnswer(
                migrationBuilder,
                "payment-plans",
                "A small-business website (from {website}) is paid 50/50, half to start and half before launch, or in three equal payments of {website-in-three}. Booking sites (from {booking}), shops (from {shop}) and custom systems (from {system}) are paid in stages set out in your written offer.");
            UpdateAnswer(
                migrationBuilder,
                "move-up",
                "You do not start from scratch. If you move up to a bigger service within 12 months, you pay only the difference between the two prices. For example, it costs {move-up-booking} to move from a website to a website with online booking.");
            UpdateAnswer(
                migrationBuilder,
                "shop-fees",
                "No. Card payments go straight to your own Stripe account. You pay only Stripe's standard card fee and nothing extra to us.");
            UpdateAnswer(
                migrationBuilder,
                "system-spec",
                "Because guessing the price of custom software ends badly for both sides. For {description} we map out every screen, rule, price and timescale in writing first. If you go ahead, that {description} comes off the final price.");
            UpdateAnswer(
                migrationBuilder,
                "seo-six-months",
                "Most of the heavy work happens in month one: the audit, fixing every title and description, tidying your Google profile and publishing up to 10 new pages. The six-month term spreads that work without charging a big upfront set-up fee, and Google takes a few months to move pages up.");
            UpdateAnswer(
                migrationBuilder,
                "social-groups",
                "You do, from your own profile, because most local groups block business pages and agencies. Every month we send you a ready-made calendar with the exact groups, days and text so you just copy and post in two minutes a day.");

            // The points of a place are one text, a point to a line, so the whole list is
            // written again. Only the third point changed.
            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Slug",
                keyValue: "surrey",
                column: "LocalPoints",
                value: string.Join(
                    "\n",
                    "In daily use in Surrey | We built Plumbing Handyman Surrey from zero: instant quotes, online booking, card payments, invoices and an order book, all running live for local customers every day.",
                    "Local searches, not generic pages | Someone searching in Guildford, Epsom, Woking or Kingston usually taps the first clear, fast site on their phone. We structure your pages around the towns and jobs you actually want.",
                    "Face to face or by phone | Being based in Surrey means we can talk through your site over a coffee or on a quick call, with no account managers and no overseas ticket queues.",
                    "Pay once, no monthly trap | Many local firms are stuck paying every month for a template they lose if they stop. Here you pay once and own the code, the domain and the content."));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Nothing to undo: the answers say the same as before, in other words.
        }

        private static void UpdateAnswer(MigrationBuilder migrationBuilder, string code, string answer)
        {
            migrationBuilder.UpdateData(
                table: "Faqs",
                keyColumn: "Code",
                keyValue: code,
                column: "Answer",
                value: answer);
        }
    }
}
