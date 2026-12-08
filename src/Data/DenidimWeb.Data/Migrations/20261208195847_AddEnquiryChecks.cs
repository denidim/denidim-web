using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEnquiryChecks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Sector",
                table: "Enquiries",
                newName: "Trade");

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "Enquiries",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(4000)",
                oldMaxLength: 4000,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HeardAbout",
                table: "Enquiries",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "NoticeSentOn",
                table: "Enquiries",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Enquiries_Concept",
                table: "Enquiries",
                sql: "\"Kind\" <> 2 OR (\"BusinessName\" IS NOT NULL AND TRIM(\"BusinessName\") <> '' AND \"Trade\" IS NOT NULL AND TRIM(\"Trade\") <> '')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Enquiries_Email",
                table: "Enquiries",
                sql: "TRIM(\"Email\") <> ''");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Enquiries_HeardAbout",
                table: "Enquiries",
                sql: "\"HeardAbout\" IN (0, 1, 2, 3, 4, 5, 6, 7, 8, 9)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Enquiries_Kind",
                table: "Enquiries",
                sql: "\"Kind\" IN (1, 2)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Enquiries_Message",
                table: "Enquiries",
                sql: "\"Kind\" <> 1 OR (\"Message\" IS NOT NULL AND TRIM(\"Message\") <> '')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Enquiries_Name",
                table: "Enquiries",
                sql: "TRIM(\"Name\") <> ''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Enquiries_Concept",
                table: "Enquiries");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Enquiries_Email",
                table: "Enquiries");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Enquiries_HeardAbout",
                table: "Enquiries");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Enquiries_Kind",
                table: "Enquiries");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Enquiries_Message",
                table: "Enquiries");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Enquiries_Name",
                table: "Enquiries");

            migrationBuilder.DropColumn(
                name: "HeardAbout",
                table: "Enquiries");

            migrationBuilder.DropColumn(
                name: "NoticeSentOn",
                table: "Enquiries");

            migrationBuilder.RenameColumn(
                name: "Trade",
                table: "Enquiries",
                newName: "Sector");

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "Enquiries",
                type: "character varying(4000)",
                maxLength: 4000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(2000)",
                oldMaxLength: 2000,
                oldNullable: true);
        }
    }
}
