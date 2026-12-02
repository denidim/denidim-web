namespace DenidimWeb.Data.Configurations
{
    using System.Collections.Generic;

    using DenidimWeb.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class PortfolioProjectConfiguration : IEntityTypeConfiguration<PortfolioProject>
    {
        public void Configure(EntityTypeBuilder<PortfolioProject> builder)
        {
            // The slug is the page's address, so two example sites can never share one, a
            // deleted one included.
            builder.HasIndex(e => e.Slug).IsUnique();

            // The two tables of pairs, each with its name and its two columns set here: an
            // example site with the services it shows, and with the kinds of business it is
            // shown under.
            builder
                .HasMany(e => e.Services)
                .WithMany(e => e.PortfolioProjects)
                .UsingEntity<Dictionary<string, object>>(
                    "PortfolioProjectServices",
                    pair => pair.HasOne<Service>().WithMany().HasForeignKey("ServiceId"),
                    pair => pair.HasOne<PortfolioProject>().WithMany().HasForeignKey("ProjectId"));

            builder
                .HasMany(e => e.Sectors)
                .WithMany(e => e.PortfolioProjects)
                .UsingEntity<Dictionary<string, object>>(
                    "PortfolioProjectSectors",
                    pair => pair.HasOne<Sector>().WithMany().HasForeignKey("SectorId"),
                    pair => pair.HasOne<PortfolioProject>().WithMany().HasForeignKey("ProjectId"));
        }
    }
}
