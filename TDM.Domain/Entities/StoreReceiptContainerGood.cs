using System;
using System.Collections.Generic;
using System.Text;
using TDM.Domain.Common;
using TDM.Domain.Exceptions;

namespace TDM.Domain.Entities
{
    public class StoreReceiptContainerGood:BaseEntity
    {
        public Guid? SourceGoodId { get; private set; }

        public Guid StoreReceiptContainerId { get; private set; } 
        public StoreReceiptContainer StoreReceiptContainer { get; private set; }
        public Guid CommodityId { get; private set; }
        public Commodity Commodity { get; private set; }
        public Guid PackageId { get; private set; }
        public Package Package { get; private set; }
        public string BrandName { get; private set; }
        public bool NoBrandName { get; private set; }
        public decimal PackNB { get; private set; }
        public decimal GrossWeight { get; private set; }
        public decimal NetWeight { get; private set; }
        public decimal Volume { get; private set; }
        public bool IsHeavy { get; private set; } = false;
        public bool IsNonPalletized { get; private set; } = false;
        public bool IsDamaged { get; private set; } = false;
        public bool IsVoluminous { get; private set; } = false;
        public bool IsDangerous { get; private set; } = false;
        public bool DangerousNotNoticed { get; private set; } = false;
        StoreReceiptContainerGood()
        {
        }

        public StoreReceiptContainerGood(
            Guid storeReceiptContainerId,
            Guid commodityId,
            Guid packageId,
            string brandName,
            bool noBrandName,
            decimal packNB,
            decimal grossWeight,
            decimal netWeight,
            decimal volume,
            bool isHeavy,
            bool isNonPalletized,
            bool isDamaged,
            bool isVoluminous,
            bool isDangerous,
            bool dangerousNotNoticed)
        {
            SetProperty(
                storeReceiptContainerId,
                commodityId,
                packageId,
                brandName,
                noBrandName,
                packNB,
                grossWeight,
                netWeight,
                volume,
                isHeavy,
                isNonPalletized,
                isDamaged,
                isVoluminous,
                isDangerous,
                dangerousNotNoticed);
        }

        public void SetRevisionSource(Guid sourceGoodId)
        {
            if (sourceGoodId == Guid.Empty || sourceGoodId == Id)
                throw new DomainValidationException("Invalid revision source good.");
            SourceGoodId = sourceGoodId;
        }

        public void Update(
            Guid storeReceiptContainerId,
            Guid commodityId,
            Guid packageId,
            string brandName,
            bool noBrandName,
            decimal packNB,
            decimal grossWeight,
            decimal netWeight,
            decimal volume,
            bool isHeavy,
            bool isNonPalletized,
            bool isDamaged,
            bool isVoluminous,
            bool isDangerous,
            bool dangerousNotNoticed)
        {
            SetProperty(
                storeReceiptContainerId,
                commodityId,
                packageId,
                brandName,
                noBrandName,
                packNB,
                grossWeight,
                netWeight,
                volume,
                isHeavy,
                isNonPalletized,
                isDamaged,
                isVoluminous,
                isDangerous,
                dangerousNotNoticed);
        }

        private void SetProperty(
            Guid storeReceiptContainerId,
            Guid commodityId,
            Guid packageId,
            string brandName,
            bool noBrandName,
            decimal packNB,
            decimal grossWeight,
            decimal netWeight,
            decimal volume,
            bool isHeavy,
            bool isNonPalletized,
            bool isDamaged,
            bool isVoluminous,
            bool isDangerous,
            bool dangerousNotNoticed)
        {
            Validate(
                storeReceiptContainerId,
                commodityId,
                packageId,
                packNB,
                grossWeight,
                netWeight,
                volume);

            StoreReceiptContainerId = storeReceiptContainerId;
            CommodityId = commodityId;
            PackageId = packageId;
            BrandName = brandName;
            NoBrandName = noBrandName;
            PackNB = packNB;
            GrossWeight = grossWeight;
            NetWeight = netWeight;
            Volume = volume;
            IsHeavy = isHeavy;
            IsNonPalletized = isNonPalletized;
            IsDamaged = isDamaged;
            IsVoluminous = isVoluminous;
            IsDangerous = isDangerous;
            DangerousNotNoticed = dangerousNotNoticed;
        }

        private void Validate(
            Guid storeReceiptContainerId,
            Guid commodityId,
            Guid packageId,
            decimal packNB,
            decimal grossWeight,
            decimal netWeight,
            decimal volume)
        {
            if (storeReceiptContainerId == Guid.Empty)
                throw new DomainValidationException("Store receipt container is required.");

            if (commodityId == Guid.Empty)
                throw new DomainValidationException("Commodity is required.");

            if (packageId == Guid.Empty)
                throw new DomainValidationException("Package is required.");

            if (packNB <= 0)
                throw new DomainValidationException("Package quantity must be greater than zero.");

            if (grossWeight < 0)
                throw new DomainValidationException("Gross weight cannot be negative.");

            if (netWeight < 0)
                throw new DomainValidationException("Net weight cannot be negative.");

            if (volume <= 0)
                throw new DomainValidationException("Volume must be greater than zero.");
        }
    }
}

