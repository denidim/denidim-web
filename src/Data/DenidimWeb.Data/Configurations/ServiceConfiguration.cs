namespace DenidimWeb.Data.Configurations
{
    using DenidimWeb.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            // The slug is the page's address, so two services can never share one. The rule
            // counts a deleted service too: an address that was once public is not handed to
            // another page.
            builder.HasIndex(e => e.Slug).IsUnique();

            // Pounds and pence.
            builder.Property(e => e.Price).HasPrecision(10, 2);
        }
    }
}
