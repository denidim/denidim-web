namespace DenidimWeb.Data.Configurations
{
    using System.Collections.Generic;

    using DenidimWeb.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class AddOnConfiguration : IEntityTypeConfiguration<AddOn>
    {
        public void Configure(EntityTypeBuilder<AddOn> builder)
        {
            // As for the services (ServiceConfiguration).
            builder.ToTable("AddOns", table => table.HasCheckConstraint("CK_AddOns_Price", "\"Price\" >= 0"));

            // Two add-ons with one code would leave the seeder unable to tell which is which. A
            // deleted add-on keeps its code, so its row is still counted as there.
            builder.HasIndex(e => e.Code).IsUnique();

            // Pounds and pence.
            builder.Property(e => e.Price).HasPrecision(10, 2);

            // One add-on goes with several services and one service has several add-ons. The
            // table between the two holds a row for each pair. The table and its two columns
            // are named here; left alone they are named after the lists in the two classes,
            // "AddOnsId" and "ServicesId".
            builder
                .HasMany(e => e.Services)
                .WithMany(e => e.AddOns)
                .UsingEntity<Dictionary<string, object>>(
                    "ServiceAddOns",
                    pair => pair.HasOne<Service>().WithMany().HasForeignKey("ServiceId"),
                    pair => pair.HasOne<AddOn>().WithMany().HasForeignKey("AddOnId"));
        }
    }
}
