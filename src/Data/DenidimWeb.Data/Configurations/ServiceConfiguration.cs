namespace DenidimWeb.Data.Configurations
{
    using DenidimWeb.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            // No price is below zero, so a mistake in the code or in the admin panel cannot put
            // one on a page. The two prices a service may leave empty need nothing more: a check
            // passes an empty column. Written in SQL that PostgreSQL and Sqlite both read: the
            // tests run on Sqlite, which keeps a decimal as text (PriceChecksTests).
            builder.ToTable(
                "Services",
                table =>
                {
                    table.HasCheckConstraint("CK_Services_Price", "\"Price\" >= 0");
                    table.HasCheckConstraint("CK_Services_DescriptionPrice", "\"DescriptionPrice\" >= 0");
                    table.HasCheckConstraint("CK_Services_HourPrice", "\"HourPrice\" >= 0");
                });

            // The slug is the page's address, so two services can never share one. The rule
            // counts a deleted service too: an address that was once public is not handed to
            // another page.
            builder.HasIndex(e => e.Slug).IsUnique();

            // Pounds and pence.
            builder.Property(e => e.Price).HasPrecision(10, 2);
            builder.Property(e => e.DescriptionPrice).HasPrecision(10, 2);
            builder.Property(e => e.HourPrice).HasPrecision(10, 2);

            // The two links of the ladder each point at another service. Neither has a list on
            // the other side: no page asks a service which ones name it as their step.
            builder.HasOne(e => e.StepBefore).WithMany().HasForeignKey(e => e.StepBeforeId);
            builder.HasOne(e => e.StepAfter).WithMany().HasForeignKey(e => e.StepAfterId);
        }
    }
}
