using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPortfolioProjectPageBlocks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsConceptDemo",
                table: "PortfolioProjects",
                newName: "IsExample");

            migrationBuilder.AddColumn<string>(
                name: "Does",
                table: "PortfolioProjects",
                type: "character varying(1500)",
                maxLength: 1500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Lede",
                table: "PortfolioProjects",
                type: "character varying(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PriceNote",
                table: "PortfolioProjects",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TryThis",
                table: "PortfolioProjects",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhenYours",
                table: "PortfolioProjects",
                type: "character varying(1500)",
                maxLength: 1500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Does",
                table: "PortfolioProjects");

            migrationBuilder.DropColumn(
                name: "Lede",
                table: "PortfolioProjects");

            migrationBuilder.DropColumn(
                name: "PriceNote",
                table: "PortfolioProjects");

            migrationBuilder.DropColumn(
                name: "TryThis",
                table: "PortfolioProjects");

            migrationBuilder.DropColumn(
                name: "WhenYours",
                table: "PortfolioProjects");

            migrationBuilder.RenameColumn(
                name: "IsExample",
                table: "PortfolioProjects",
                newName: "IsConceptDemo");
        }
    }
}
