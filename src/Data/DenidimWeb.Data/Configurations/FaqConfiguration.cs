namespace DenidimWeb.Data.Configurations
{
    using DenidimWeb.Data.Models;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class FaqConfiguration : IEntityTypeConfiguration<Faq>
    {
        public void Configure(EntityTypeBuilder<Faq> builder)
        {
            // Two questions with one code would leave the seeder unable to tell which is which.
            // A deleted question keeps its code, so its row is still counted as there.
            builder.HasIndex(e => e.Code).IsUnique();
        }
    }
}
