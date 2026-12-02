using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class PortfolioProjectsAsPages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Written before the site went live, when this table had never held a row: the two
            // columns that go take no data with them, and the new ones that may not be empty
            // have no row to be empty in.
            migrationBuilder.DropColumn(
                name: "Sector",
                table: "PortfolioProjects");

            // The tool wrote this as "Title" renamed to "MetaTitle", because the two are the
            // same size. They are not the same thing: the old title was the site's short name.
            // So the old column is dropped and the new one added, like the rest.
            migrationBuilder.DropColumn(
                name: "Title",
                table: "PortfolioProjects");

            migrationBuilder.AddColumn<string>(
                name: "MetaTitle",
                table: "PortfolioProjects",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Heading",
                table: "PortfolioProjects",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MetaDescription",
                table: "PortfolioProjects",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "PortfolioProjects",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PlaceId",
                table: "PortfolioProjects",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "PortfolioProjects",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "PortfolioProjectSectors",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "integer", nullable: false),
                    SectorId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortfolioProjectSectors", x => new { x.ProjectId, x.SectorId });
                    table.ForeignKey(
                        name: "FK_PortfolioProjectSectors_PortfolioProjects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "PortfolioProjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PortfolioProjectSectors_Sectors_SectorId",
                        column: x => x.SectorId,
                        principalTable: "Sectors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PortfolioProjectServices",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "integer", nullable: false),
                    ServiceId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortfolioProjectServices", x => new { x.ProjectId, x.ServiceId });
                    table.ForeignKey(
                        name: "FK_PortfolioProjectServices_PortfolioProjects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "PortfolioProjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PortfolioProjectServices_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioProjects_PlaceId",
                table: "PortfolioProjects",
                column: "PlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioProjects_Slug",
                table: "PortfolioProjects",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioProjectSectors_SectorId",
                table: "PortfolioProjectSectors",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioProjectServices_ServiceId",
                table: "PortfolioProjectServices",
                column: "ServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioProjects_Places_PlaceId",
                table: "PortfolioProjects",
                column: "PlaceId",
                principalTable: "Places",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioProjects_Places_PlaceId",
                table: "PortfolioProjects");

            migrationBuilder.DropTable(
                name: "PortfolioProjectSectors");

            migrationBuilder.DropTable(
                name: "PortfolioProjectServices");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioProjects_PlaceId",
                table: "PortfolioProjects");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioProjects_Slug",
                table: "PortfolioProjects");

            migrationBuilder.DropColumn(
                name: "Heading",
                table: "PortfolioProjects");

            migrationBuilder.DropColumn(
                name: "MetaDescription",
                table: "PortfolioProjects");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "PortfolioProjects");

            migrationBuilder.DropColumn(
                name: "PlaceId",
                table: "PortfolioProjects");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "PortfolioProjects");

            migrationBuilder.DropColumn(
                name: "MetaTitle",
                table: "PortfolioProjects");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "PortfolioProjects",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Sector",
                table: "PortfolioProjects",
                type: "character varying(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "");
        }
    }
}
