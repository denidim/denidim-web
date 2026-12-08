using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPriceChecks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_SupportLevels_Price",
                table: "SupportLevels",
                sql: "\"Price\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Services_DescriptionPrice",
                table: "Services",
                sql: "\"DescriptionPrice\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Services_HourPrice",
                table: "Services",
                sql: "\"HourPrice\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Services_Price",
                table: "Services",
                sql: "\"Price\" >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_AddOns_Price",
                table: "AddOns",
                sql: "\"Price\" >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_SupportLevels_Price",
                table: "SupportLevels");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Services_DescriptionPrice",
                table: "Services");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Services_HourPrice",
                table: "Services");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Services_Price",
                table: "Services");

            migrationBuilder.DropCheckConstraint(
                name: "CK_AddOns_Price",
                table: "AddOns");
        }
    }
}
