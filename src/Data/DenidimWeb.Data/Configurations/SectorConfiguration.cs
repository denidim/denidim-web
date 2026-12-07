namespace DenidimWeb.Data.Configurations
{
    using System.Collections.Generic;

    using DenidimWeb.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class SectorConfiguration : IEntityTypeConfiguration<Sector>
    {
        public void Configure(EntityTypeBuilder<Sector> builder)
        {
            // The slug is the page's address, so two kinds of business can never share one, a
            // deleted one included.
            builder.HasIndex(e => e.Slug).IsUnique();

            // The service the kind starts with has no list on its side: no page asks a service
            // which kinds start with it. Its list of kinds is the pairs below, a different
            // thing.
            builder.HasOne(e => e.StartService).WithMany().HasForeignKey(e => e.StartServiceId);

            // One kind of business is suited by several services and one service suits several
            // kinds. The table between the two holds a row for each pair, with its name and
            // its two columns set here.
            builder
                .HasMany(e => e.Services)
                .WithMany(e => e.Sectors)
                .UsingEntity<Dictionary<string, object>>(
                    "SectorServices",
                    pair => pair.HasOne<Service>().WithMany().HasForeignKey("ServiceId"),
                    pair => pair.HasOne<Sector>().WithMany().HasForeignKey("SectorId"));
        }
    }
}
