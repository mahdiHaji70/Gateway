using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Configurations
{
    public class ThroughTransportDischargeConfiguration : IEntityTypeConfiguration<ThroughTransportDischarge>
    {
        public void Configure(EntityTypeBuilder<ThroughTransportDischarge> builder)
        {
            builder.ToTable("ThroughTransportDischarges", schema: "operation");

            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.Store).WithMany()
                .HasForeignKey(x => x.StoreId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.TerminalCode)
                .IsRequired()
                .HasMaxLength(4);

            builder.Property(x => x.ThroughTransportId)
                .IsRequired();

            builder.HasOne(x => x.ThroughTransportGood).WithMany()
                .HasForeignKey(x => x.ThroughTransportGoodId).OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(x => x.ThroughTransportContainerId).IsUnique()
                .HasFilter("[ThroughTransportContainerId] IS NOT NULL");

            builder.Property(x => x.DischargeDate)
                .IsRequired();

            builder.Property(x => x.PackNB)
                .IsRequired();

            builder.Property(x => x.Weight)
                .IsRequired()
                .HasPrecision(18, 3);

            builder.Property(x => x.Volume)
                .IsRequired()
                .HasPrecision(18, 3);

            builder.Property(x => x.Width).HasPrecision(18, 3);
            builder.Property(x => x.Height).HasPrecision(18, 3);
            builder.Property(x => x.Length).HasPrecision(18, 3);

            builder.Property(x => x.UnitWeight)
                .IsRequired()
                .HasPrecision(18, 3)
                .HasDefaultValue(0);

            builder.Property(x => x.IsNonPalletized)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.IsDamaged)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.IsVoluminous)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.IsDangerous)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(x => x.DangerousCode)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.Classification)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.IgnitionTemperature)
                .IsRequired(false)
                .HasPrecision(18, 3);

            builder.Property(x => x.IgnitionTemperatureUnit)
                .HasMaxLength(20)
                .IsRequired(false);

            builder.Property(x => x.IpasThroughTransportDischargeId)
                .IsRequired(false);

            builder.Property(x => x.IpasThroughTransportDischargeReceivedAt)
                .IsRequired(false);

            builder.HasOne(x => x.ThroughTransport)
                .WithMany()
                .HasForeignKey(x => x.ThroughTransportId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ThroughTransportContainer)
                .WithMany()
                .HasForeignKey(x => x.ThroughTransportContainerId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ThroughTransportId);

            builder.HasIndex(x => x.IpasThroughTransportDischargeId)
                .IsUnique()
                .HasFilter("[IpasThroughTransportDischargeId] IS NOT NULL");
        }
    }
}
