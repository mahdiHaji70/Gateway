using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Infrastructure.Persistence.Configurations
{
    public class TransportTypeConfiguration : IEntityTypeConfiguration<TransportType>
    {
        public void Configure(EntityTypeBuilder<TransportType> builder)
        {
            builder.ToTable("TransportTypes", "basicInfo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
            builder.HasData(
                new { Id = TransportTypes.Yard, Name = "انتقال به محوطه",
                    CreatedAt = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc), CreatedByUserId = Guid.Empty },
                new { Id = TransportTypes.ThroughTransport, Name = "حمل یکسره",
                    CreatedAt = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc), CreatedByUserId = Guid.Empty });
        }
    }
}
