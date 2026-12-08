namespace DenidimWeb.Data.Configurations
{
    using DenidimWeb.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class SupportLevelConfiguration : IEntityTypeConfiguration<SupportLevel>
    {
        public void Configure(EntityTypeBuilder<SupportLevel> builder)
        {
            // As for the services (ServiceConfiguration).
            builder.ToTable("SupportLevels", table => table.HasCheckConstraint("CK_SupportLevels_Price", "\"Price\" >= 0"));

            // As for the add-ons (AddOnConfiguration).
            builder.HasIndex(e => e.Code).IsUnique();

            // Pounds and pence.
            builder.Property(e => e.Price).HasPrecision(10, 2);
        }
    }
}
