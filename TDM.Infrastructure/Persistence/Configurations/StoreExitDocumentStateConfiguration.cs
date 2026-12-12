using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Configurations
{
    public class StoreExitDocumentStateConfiguration : IEntityTypeConfiguration<StoreExitDocumentState>
    {
        public void Configure(EntityTypeBuilder<StoreExitDocumentState> builder)
        {
            builder.ToTable("StoreExitDocumentStates", schema: "basicInfo");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.Code)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(x => x.Code)
                .IsUnique();
        }
    }
}
