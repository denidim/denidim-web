namespace DenidimWeb.Data.Configurations
{
    using System;
    using System.Linq;

    using DenidimWeb.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class EnquiryConfiguration : IEntityTypeConfiguration<Enquiry>
    {
        public void Configure(EntityTypeBuilder<Enquiry> builder)
        {
            int contact = (int)EnquiryKind.Contact;
            int concept = (int)EnquiryKind.HomepageConcept;

            // The database refuses what the forms refuse, so a mistake in the code cannot keep an
            // enquiry no one can answer. Written in SQL that PostgreSQL and Sqlite both read: the
            // tests run on Sqlite.
            //
            // A check passes when its answer is unknown, and a comparison with an empty column
            // is unknown. So a column that has to be there is asked for with IS NOT NULL, and
            // TRIM(...) <> '' alone would let it through empty.
            //
            // The two lists are built from their enums, so a new kind or a new answer changes a
            // check, and EF asks for the migration that changes it in the database.
            builder.ToTable(
                "Enquiries",
                table =>
                {
                    table.HasCheckConstraint("CK_Enquiries_Kind", "\"Kind\" IN (" + Numbers<EnquiryKind>() + ")");

                    table.HasCheckConstraint("CK_Enquiries_HeardAbout", "\"HeardAbout\" IN (" + Numbers<HeardAbout>() + ")");

                    // [Required] keeps them from being empty; this keeps them from being blank.
                    table.HasCheckConstraint("CK_Enquiries_Name", "TRIM(\"Name\") <> ''");
                    table.HasCheckConstraint("CK_Enquiries_Email", "TRIM(\"Email\") <> ''");

                    // A homepage cannot be designed for a firm with no name and no trade.
                    table.HasCheckConstraint(
                        "CK_Enquiries_Concept",
                        $"\"Kind\" <> {concept} OR (\"BusinessName\" IS NOT NULL AND TRIM(\"BusinessName\") <> '' AND \"Trade\" IS NOT NULL AND TRIM(\"Trade\") <> '')");

                    // A message is what the contact form is for.
                    table.HasCheckConstraint(
                        "CK_Enquiries_Message",
                        $"\"Kind\" <> {contact} OR (\"Message\" IS NOT NULL AND TRIM(\"Message\") <> '')");
                });
        }

        private static string Numbers<TEnum>()
            where TEnum : struct, Enum
        {
            return string.Join(", ", Enum.GetValuesAsUnderlyingType<TEnum>().Cast<int>());
        }
    }
}
