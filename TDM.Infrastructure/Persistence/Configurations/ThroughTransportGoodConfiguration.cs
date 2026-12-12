using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Configurations
{
    public class ThroughTransportGoodConfiguration : IEntityTypeConfiguration<ThroughTransportGood>
    {
        public void Configure(EntityTypeBuilder<ThroughTransportGood> builder)
        {
            builder.ToTable("ThroughTransportGoods", "doc");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.BillOfLadingId).IsRequired(false);
            builder.Property(x => x.Description).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.GrossWeight).HasPrecision(18, 3);
            builder.Property(x => x.NetWeight).HasPrecision(18, 3);
            builder.Property(x => x.Volume).HasPrecision(18, 3);
            builder.Property(x => x.PackageQuantity).HasPrecision(18, 3);
            builder.HasOne(x => x.ThroughTransport).WithMany(x => x.ThroughTransportGoods)
                .HasForeignKey(x => x.ThroughTransportId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Commodity).WithMany()
                .HasForeignKey(x => x.CommodityId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Package).WithMany()
                .HasForeignKey(x => x.PackageId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
