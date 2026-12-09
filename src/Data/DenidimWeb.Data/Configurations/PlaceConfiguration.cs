namespace DenidimWeb.Data.Configurations
{
    using DenidimWeb.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class PlaceConfiguration : IEntityTypeConfiguration<Place>
    {
        public void Configure(EntityTypeBuilder<Place> builder)
        {
            // The slug is the page's address, so two places can never share one, a deleted one
            // included.
            builder.HasIndex(e => e.Slug).IsUnique();

            // The service a place starts with has no list on its side.
            builder.HasOne(e => e.StartService).WithMany().HasForeignKey(e => e.StartServiceId);
        }
    }
}
