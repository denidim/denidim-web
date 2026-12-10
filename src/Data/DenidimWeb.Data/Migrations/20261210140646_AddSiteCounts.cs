using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSiteCounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SiteCounts",
                columns: table => new
                {
                    Day = table.Column<DateOnly>(type: "date", nullable: false),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    Count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteCounts", x => new { x.Day, x.Kind });
                    table.CheckConstraint("CK_SiteCounts_Count", "\"Count\" >= 0");
                    table.CheckConstraint("CK_SiteCounts_Kind", "\"Kind\" IN (0, 1, 2, 3, 4, 5)");
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiteCounts");
        }
    }
}
