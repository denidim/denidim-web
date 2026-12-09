using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFaqCodeAndPlacePageBlocks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Lede",
                table: "Places",
                type: "character varying(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalHeading",
                table: "Places",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalPoints",
                table: "Places",
                type: "character varying(1500)",
                maxLength: 1500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StartServiceId",
                table: "Places",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Faqs",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Places_StartServiceId",
                table: "Places",
                column: "StartServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Faqs_Code",
                table: "Faqs",
                column: "Code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Services_StartServiceId",
                table: "Places",
                column: "StartServiceId",
                principalTable: "Services",
                principalColumn: "Id");

            // On a database that already has the live firm seeded, add Surrey and link the firm
            // to it here: the seeder never writes over a row that is already there.
            migrationBuilder.Sql(
                """
                INSERT INTO "Places" ("CreatedOn", "DisplayOrder", "Heading", "IsDeleted", "IsVisible", "Lede", "LocalHeading", "LocalPoints", "MetaDescription", "MetaTitle", "Name", "Slug", "StartServiceId")
                SELECT
                    CURRENT_TIMESTAMP,
                    1,
                    'Web design in Surrey.',
                    FALSE,
                    TRUE,
                    'Custom websites, online booking systems and shops for trades and small businesses across Surrey. Pay once, own everything outright, and talk directly to the developer who builds it.',
                    'Built for Surrey businesses, proven here.',
                    E'In daily use in Surrey | We built Plumbing Handyman Surrey from zero: instant quotes, online booking, card payments, invoices and an order book, all running live for local customers every day.\nLocal searches, not generic pages | Someone searching in Guildford, Epsom, Woking or Kingston usually taps the first clear, fast site on their phone. We structure your pages around the towns and jobs you actually want.\nFace to face or by phone | Being based in Surrey means we can talk through your site over a coffee or on a quick call — no account managers and no overseas ticket queues.\nPay once, no monthly trap | Many local firms are stuck paying every month for a template they lose if they stop. Here you pay once and own the code, the domain and the content.',
                    'Custom websites, online booking and shops for Surrey businesses, {price}. Pay once and own your site, domain and code. Free homepage concept in 24 hours.',
                    'Web Design in Surrey {price}, Pay Once and Own It',
                    'Surrey',
                    'surrey',
                    (SELECT "Id" FROM "Services" WHERE "Slug" = 'small-business-website' LIMIT 1)
                WHERE EXISTS (SELECT 1 FROM "PortfolioProjects" WHERE "Slug" = 'plumbing-handyman-surrey')
                  AND NOT EXISTS (SELECT 1 FROM "Places" WHERE "Slug" = 'surrey');

                UPDATE "PortfolioProjects"
                SET "PlaceId" = (SELECT "Id" FROM "Places" WHERE "Slug" = 'surrey')
                WHERE "Slug" = 'plumbing-handyman-surrey' AND "PlaceId" IS NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE \"PortfolioProjects\" SET \"PlaceId\" = NULL WHERE \"Slug\" = 'plumbing-handyman-surrey';");

            migrationBuilder.DropForeignKey(
                name: "FK_Places_Services_StartServiceId",
                table: "Places");

            migrationBuilder.DropIndex(
                name: "IX_Places_StartServiceId",
                table: "Places");

            migrationBuilder.DropIndex(
                name: "IX_Faqs_Code",
                table: "Faqs");

            migrationBuilder.DropColumn(
                name: "Lede",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "LocalHeading",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "LocalPoints",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "StartServiceId",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Faqs");
        }
    }
}
