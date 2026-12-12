using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Configurations
{
    public class StoreExitDocumentConfiguration : IEntityTypeConfiguration<StoreExitDocument>
    {
        public void Configure(EntityTypeBuilder<StoreExitDocument> builder)
        {
            builder.ToTable("StoreExitDocuments", schema: "doc");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Voyage)
                .WithMany()
                .HasForeignKey(x => x.VoyageId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Serial)
                .HasMaxLength(64)
                .IsRequired();

            builder.HasIndex(x => x.Serial)
                .IsUnique();

            builder.Property(x => x.VehicleNumber)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasOne(x => x.StoreReceiptHead)
                .WithMany(x => x.StoreExitDocuments)
                .HasForeignKey(x => x.StoreReceiptHeadId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.StoreExitDocumentState)
                .WithMany(x => x.StoreExitDocuments)
                .HasForeignKey(x => x.StoreExitDocumentStateId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.StoreReceiptHeadId);
            builder.HasIndex(x => x.StoreExitDocumentStateId);
        }
    }
}
