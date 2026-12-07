namespace DenidimWeb.Data.Configurations
{
    using DenidimWeb.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class PortfolioProjectAddOnConfiguration : IEntityTypeConfiguration<PortfolioProjectAddOn>
    {
        public void Configure(EntityTypeBuilder<PortfolioProjectAddOn> builder)
        {
            // The database refuses a count below the model's, so a mistake in the code or in
            // the admin panel cannot leave a pair that adds nothing, or takes away, from the
            // price. Written in SQL that PostgreSQL and Sqlite both read: the tests run on
            // Sqlite.
            builder.ToTable(
                "PortfolioProjectAddOns",
                table => table.HasCheckConstraint(
                    "CK_PortfolioProjectAddOns_Count",
                    "\"Count\" >= " + PortfolioProjectAddOn.MinCount));

            builder.HasKey(e => new { e.ProjectId, e.AddOnId });

            builder.HasOne(e => e.Project).WithMany(e => e.AddOns).HasForeignKey(e => e.ProjectId);

            // An add-on has no list of the examples that show it: no page asks.
            builder.HasOne(e => e.AddOn).WithMany().HasForeignKey(e => e.AddOnId);
        }
    }
}
