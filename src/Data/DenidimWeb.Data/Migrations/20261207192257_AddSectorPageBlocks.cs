using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSectorPageBlocks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Lede",
                table: "Sectors",
                type: "character varying(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Needs",
                table: "Sectors",
                type: "character varying(1500)",
                maxLength: 1500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NeedsHeading",
                table: "Sectors",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StartServiceId",
                table: "Sectors",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sectors_StartServiceId",
                table: "Sectors",
                column: "StartServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sectors_Services_StartServiceId",
                table: "Sectors",
                column: "StartServiceId",
                principalTable: "Services",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sectors_Services_StartServiceId",
                table: "Sectors");

            migrationBuilder.DropIndex(
                name: "IX_Sectors_StartServiceId",
                table: "Sectors");

            migrationBuilder.DropColumn(
                name: "Lede",
                table: "Sectors");

            migrationBuilder.DropColumn(
                name: "Needs",
                table: "Sectors");

            migrationBuilder.DropColumn(
                name: "NeedsHeading",
                table: "Sectors");

            migrationBuilder.DropColumn(
                name: "StartServiceId",
                table: "Sectors");
        }
    }
}
