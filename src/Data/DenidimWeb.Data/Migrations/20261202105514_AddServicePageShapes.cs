using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddServicePageShapes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Includes",
                table: "SupportLevels",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DescriptionPrice",
                table: "Services",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExampleHeading",
                table: "Services",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Examples",
                table: "Services",
                type: "character varying(1500)",
                maxLength: 1500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "HourPrice",
                table: "Services",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Process",
                table: "Services",
                type: "character varying(1500)",
                maxLength: 1500,
                nullable: true);

            // What the seeding gives a new database, for the rows of a database that is
            // already there: the seeding never writes over a row it has added before.
            //
            // The heading above the example was written in the view until now, the same for
            // every service that has an example.
            migrationBuilder.Sql(
                "UPDATE \"Services\" SET \"ExampleHeading\" = 'How your customer uses it.' WHERE \"ExampleSteps\" IS NOT NULL AND \"ExampleSteps\" <> '';");

            // What a month of each level of support covers. A level has no address to know it
            // by, so it is found through a service it looks after.
            migrationBuilder.Sql(
                "UPDATE \"SupportLevels\" SET \"Includes\" = 'Hosting, the security certificate, backups, updates and monitoring, with up to 2 small changes a month.' WHERE \"Id\" IN (SELECT \"SupportLevelId\" FROM \"Services\" WHERE \"Slug\" = 'small-business-website');");
            migrationBuilder.Sql(
                "UPDATE \"SupportLevels\" SET \"Includes\" = 'Everything in the level for a small website, plus a backup of the database every day and up to 8 small changes a month.' WHERE \"Id\" IN (SELECT \"SupportLevelId\" FROM \"Services\" WHERE \"Slug\" = 'website-with-booking-and-quotes');");
            migrationBuilder.Sql(
                "UPDATE \"SupportLevels\" SET \"Includes\" = 'Agreed in writing together with the system.' WHERE \"Id\" IN (SELECT \"SupportLevelId\" FROM \"Services\" WHERE \"Slug\" = 'bespoke-booking-system');");

            // The two prices that had no row to be kept in.
            migrationBuilder.Sql(
                "UPDATE \"Services\" SET \"DescriptionPrice\" = 500 WHERE \"Slug\" = 'bespoke-booking-system';");
            migrationBuilder.Sql(
                "UPDATE \"Services\" SET \"HourPrice\" = 60 WHERE \"Slug\" = 'website-support';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Includes",
                table: "SupportLevels");

            migrationBuilder.DropColumn(
                name: "DescriptionPrice",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ExampleHeading",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Examples",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "HourPrice",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Process",
                table: "Services");
        }
    }
}
