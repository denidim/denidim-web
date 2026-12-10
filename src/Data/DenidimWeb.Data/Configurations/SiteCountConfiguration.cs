namespace DenidimWeb.Data.Configurations
{
    using System;
    using System.Linq;

    using DenidimWeb.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class SiteCountConfiguration : IEntityTypeConfiguration<SiteCount>
    {
        public void Configure(EntityTypeBuilder<SiteCount> builder)
        {
            // One row for a day and a kind. Two visitors counted in the same moment cannot make
            // two rows of one sum: the second is refused, and its count is added to the first
            // (SiteCountsService).
            builder.HasKey(e => new { e.Day, e.Kind });

            // A kind the site does not know, or a sum below zero, is a mistake in the code. The
            // list is built from the enum, so a new kind changes the check, and EF asks for the
            // migration that changes it in the database. Written in SQL that PostgreSQL and
            // Sqlite both read: the tests run on Sqlite.
            string kinds = string.Join(", ", Enum.GetValues<SiteCountKind>().Select(kind => (int)kind));
            builder.ToTable(
                "SiteCounts",
                table =>
                {
                    table.HasCheckConstraint("CK_SiteCounts_Kind", "\"Kind\" IN (" + kinds + ")");
                    table.HasCheckConstraint("CK_SiteCounts_Count", "\"Count\" >= 0");
                });
        }
    }
}
