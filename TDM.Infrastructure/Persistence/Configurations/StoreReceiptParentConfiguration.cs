using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Configurations
{
    public class StoreReceiptParentConfiguration : IEntityTypeConfiguration<StoreReceiptParent>
    {
        public void Configure(EntityTypeBuilder<StoreReceiptParent> builder)
        {
            builder.ToTable("StoreReceiptParents", "doc", table =>
                table.HasCheckConstraint("CK_StoreReceiptParents_DifferentReceipts", "[StoreReceiptHeadId] <> [ParentStoreReceiptHeadId]"));
            builder.HasKey(x => new { x.StoreReceiptHeadId, x.ParentStoreReceiptHeadId });
            builder.HasIndex(x => x.ParentStoreReceiptHeadId);
            builder.HasOne(x => x.StoreReceiptHead).WithMany(x => x.Parents)
                .HasForeignKey(x => x.StoreReceiptHeadId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.ParentStoreReceiptHead).WithMany()
                .HasForeignKey(x => x.ParentStoreReceiptHeadId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
