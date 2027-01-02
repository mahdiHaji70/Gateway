using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TDM.Domain.Enums;
using TDM.Domain.Entities;

namespace TDM.Infrastructure.Persistence.Configurations
{
 
    public class StoreReceiptStateConfiguration : IEntityTypeConfiguration<StoreReceiptState>
    {
        public void Configure(EntityTypeBuilder<StoreReceiptState> builder)
        {
            builder.ToTable("StoreReceiptStates", schema: "basicInfo");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasData(
                new { Id = StoreReceiptStatuses.Active, Name = "فعال", Code = "TDM_ACTIVE",
                    CreatedAt = new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc), CreatedByUserId = Guid.Empty },
                new { Id = StoreReceiptStatuses.Renamed, Name = "تغییر نام یافته", Code = "TDM_RENAMED",
                    CreatedAt = new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc), CreatedByUserId = Guid.Empty },
                new { Id = StoreReceiptStatuses.Forwarded, Name = "فورواردری شده", Code = "TDM_FORWARDED",
                    CreatedAt = new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc), CreatedByUserId = Guid.Empty },
                new { Id = StoreReceiptStatuses.Transferred, Name = "صلح‌نامه شده", Code = "TDM_TRANSFERRED",
                    CreatedAt = new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc), CreatedByUserId = Guid.Empty },
                new { Id = StoreReceiptStatuses.Consolidated, Name = "تجمیع شده", Code = "TDM_CONSOLIDATED",
                    CreatedAt = new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc), CreatedByUserId = Guid.Empty },
                new { Id = StoreReceiptStatuses.Split, Name = "تفکیک شده", Code = "TDM_SPLIT",
                    CreatedAt = new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc), CreatedByUserId = Guid.Empty },
                new { Id = StoreReceiptStatuses.Revised, Name = "اصلاح‌شده", Code = "TDM_REVISED",
                    CreatedAt = new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc), CreatedByUserId = Guid.Empty });
        }
    }
}
