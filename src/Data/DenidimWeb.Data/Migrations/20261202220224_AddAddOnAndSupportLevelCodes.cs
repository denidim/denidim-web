using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DenidimWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAddOnAndSupportLevelCodes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "SupportLevels",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "AddOns",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportLevels_Code",
                table: "SupportLevels",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AddOns_Code",
                table: "AddOns",
                column: "Code",
                unique: true);

            // The rows the seeding added before there were codes get theirs, found by the name
            // the seeding gave them. Safe once, here: no admin panel has existed to rename one.
            // On a new database the tables are empty and nothing is found. The card payment is
            // found by the start of its name, which leaves the pound sign out of the SQL.
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"Code\" = 'extra-page' WHERE \"Name\" = 'An extra page';");
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"Code\" = 'card-payment' WHERE \"Name\" LIKE 'Card payment at booking%';");
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"Code\" = 'invoices' WHERE \"Name\" = 'Invoices as PDF, sent by email';");
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"Code\" = 'staff-calendars' WHERE \"Name\" = 'A separate calendar for each member of staff, up to 5';");
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"Code\" = 'customer-accounts' WHERE \"Name\" = 'Customer accounts with a password';");
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"Code\" = 'product-variants' WHERE \"Name\" = 'Product variants with their own stock (sizes, colours)';");
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"Code\" = 'discount-codes' WHERE \"Name\" = 'Discount codes';");
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"Code\" = 'delivery-by-weight' WHERE \"Name\" = 'Delivery priced by weight';");
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"Code\" = 'more-products' WHERE \"Name\" = 'Entering more products';");
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"Code\" = 'program-link' WHERE \"Name\" = 'A link to another program (accounting, stock, eBay)';");

            migrationBuilder.Sql("UPDATE \"SupportLevels\" SET \"Code\" = 'small-website' WHERE \"Name\" = 'A small website';");
            migrationBuilder.Sql("UPDATE \"SupportLevels\" SET \"Code\" = 'booking-or-shop' WHERE \"Name\" = 'A website with booking or a shop';");
            migrationBuilder.Sql("UPDATE \"SupportLevels\" SET \"Code\" = 'custom-system' WHERE \"Name\" = 'A custom system';");

            // The numbers that order the rows now go up in tens, to leave room between two. Ten
            // times each keeps the rows in the order they are in.
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"DisplayOrder\" = \"DisplayOrder\" * 10;");
            migrationBuilder.Sql("UPDATE \"SupportLevels\" SET \"DisplayOrder\" = \"DisplayOrder\" * 10;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE \"AddOns\" SET \"DisplayOrder\" = \"DisplayOrder\" / 10;");
            migrationBuilder.Sql("UPDATE \"SupportLevels\" SET \"DisplayOrder\" = \"DisplayOrder\" / 10;");

            migrationBuilder.DropIndex(
                name: "IX_SupportLevels_Code",
                table: "SupportLevels");

            migrationBuilder.DropIndex(
                name: "IX_AddOns_Code",
                table: "AddOns");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "SupportLevels");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "AddOns");
        }
    }
}
