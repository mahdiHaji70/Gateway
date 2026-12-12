using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Configurations
{
    public class ThroughTransportContainerConfiguration : IEntityTypeConfiguration<ThroughTransportContainer>
    {
        public void Configure(EntityTypeBuilder<ThroughTransportContainer> builder)
        {
            builder.ToTable("ThroughTransportContainers", "doc");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.BillOfLadingId).IsRequired(false);
            builder.HasOne(x => x.ThroughTransport).WithMany(x => x.ThroughTransportContainers)
                .HasForeignKey(x => x.ThroughTransportId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Container).WithMany()
                .HasForeignKey(x => x.ContainerId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
