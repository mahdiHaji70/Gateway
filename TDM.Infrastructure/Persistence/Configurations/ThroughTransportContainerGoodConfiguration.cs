using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Configurations
{
    public class ThroughTransportContainerGoodConfiguration : IEntityTypeConfiguration<ThroughTransportContainerGood>
    {
        public void Configure(EntityTypeBuilder<ThroughTransportContainerGood> builder)
        {
            builder.ToTable("ThroughTransportContainerGoods", "doc");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Description).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.Weight).HasPrecision(18, 3);
            builder.Property(x => x.PackageQuantity).HasPrecision(18, 3);
            builder.HasOne(x => x.ThroughTransportContainer).WithMany(x => x.ThroughTransportContainerGoods)
                .HasForeignKey(x => x.ThroughTransportContainerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Commodity).WithMany()
                .HasForeignKey(x => x.CommodityId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Package).WithMany()
                .HasForeignKey(x => x.PackageId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
