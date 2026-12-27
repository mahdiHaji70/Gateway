using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Configurations
{
    public class ThroughTransportConfiguration : IEntityTypeConfiguration<ThroughTransport>
    {
        public void Configure(EntityTypeBuilder<ThroughTransport> builder)
        {
            builder.ToTable("ThroughTransports", "doc");
            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.CargoType).WithMany()
                .HasForeignKey(x => x.CargoTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.TerminalCode).HasMaxLength(100).IsRequired();
            builder.Property(x => x.No).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Port).HasMaxLength(100).IsRequired();
            builder.Property(x => x.CustomsProcedureCode).HasMaxLength(100).IsRequired();
            builder.Property(x => x.CustomsProcedure).HasMaxLength(100).IsRequired();
            builder.HasOne(x => x.Voyage).WithMany()
                .HasForeignKey(x => x.VoyageId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.VoyageShippingAgent).WithMany()
                .HasForeignKey(x => x.VoyageShippingAgentId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.CargoOwner).WithMany()
                .HasForeignKey(x => x.CargoOwnerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.CargoOwnerRep).WithMany()
                .HasForeignKey(x => x.CargoOwnerRepId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.ArrivalType).WithMany()
                .HasForeignKey(x => x.ArrivalTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.CountryOrigin).WithMany()
                .HasForeignKey(x => x.CountryOriginId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.CityOrigin).WithMany()
                .HasForeignKey(x => x.CityOriginId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.CountryDestination).WithMany()
                .HasForeignKey(x => x.CountryDestinationId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => new { x.TerminalCode, x.IpasThroughTransportId }).IsUnique();
            builder.HasIndex(x => new { x.TerminalCode, x.No }).IsUnique();
        }
    }
}
