using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddServicePageBlocks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExampleName",
                table: "Services",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExampleSteps",
                table: "Services",
                type: "character varying(1500)",
                maxLength: 1500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Facts",
                table: "Services",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Included",
                table: "Services",
                type: "character varying(3000)",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LadderNote",
                table: "Services",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Lede",
                table: "Services",
                type: "character varying(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NotIncluded",
                table: "Services",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StepAfterId",
                table: "Services",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StepBeforeId",
                table: "Services",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Services_StepAfterId",
                table: "Services",
                column: "StepAfterId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_StepBeforeId",
                table: "Services",
                column: "StepBeforeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Services_StepAfterId",
                table: "Services",
                column: "StepAfterId",
                principalTable: "Services",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Services_StepBeforeId",
                table: "Services",
                column: "StepBeforeId",
                principalTable: "Services",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Services_Services_StepAfterId",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_Services_StepBeforeId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_StepAfterId",
                table: "Services");

            migrationBuilder.DropIndex(
                name: "IX_Services_StepBeforeId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ExampleName",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "ExampleSteps",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Facts",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Included",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "LadderNote",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "Lede",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "NotIncluded",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "StepAfterId",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "StepBeforeId",
                table: "Services");
        }
    }
}
