using TDM.Domain.Common;
using TDM.Domain.Exceptions;

namespace TDM.Domain.Entities
{
    public class ThroughTransportGood : BaseEntity
    {
        public Guid CommodityId { get; private set; }
        public Guid? BillOfLadingId { get; private set; }
        public Guid PackageId { get; private set; }
        public string Description { get; private set; } = null!;
        public decimal GrossWeight { get; private set; }
        public decimal NetWeight { get; private set; }
        public decimal Volume { get; private set; }
        public decimal PackageQuantity { get; private set; }
        public Guid ThroughTransportId { get; private set; }
        public ThroughTransport ThroughTransport { get; private set; } = null!;
        public Commodity Commodity { get; private set; } = null!;
        public Package Package { get; private set; } = null!;

        private ThroughTransportGood() { }

        public ThroughTransportGood(
            Guid commodityId,
            Guid packageId,
            string description,
            decimal grossWeight,
            decimal netWeight,
            decimal packageQuantity,
            decimal volume,
            Guid? billOfLadingId = null)
        {
            SetProperty(
                commodityId,
                packageId,
                description,
                grossWeight,
                netWeight,
                packageQuantity,
                volume,
                billOfLadingId);
        }

        private void SetProperty(
            Guid commodityId,
            Guid packageId,
            string description,
            decimal grossWeight,
            decimal netWeight,
            decimal packageQuantity,
            decimal volume,
            Guid? billOfLadingId)
        {
            Validate(
                commodityId,
                packageId,
                grossWeight,
                netWeight,
                packageQuantity,
                volume);

            CommodityId = commodityId;
            BillOfLadingId = billOfLadingId;
            PackageId = packageId;
            Description = description?.Trim() ?? string.Empty;
            GrossWeight = grossWeight;
            NetWeight = netWeight;
            PackageQuantity = packageQuantity;
            Volume = volume;
        }

        private void Validate(
            Guid commodityId,
            Guid packageId,
            decimal grossWeight,
            decimal netWeight,
            decimal packageQuantity,
            decimal volume)
        {
            if (commodityId == Guid.Empty)
                throw new DomainValidationException("CommodityId is required.");
            if (packageId == Guid.Empty)
                throw new DomainValidationException("PackageId is required.");
            if (grossWeight < 0)
                throw new DomainValidationException("GrossWeight cannot be negative.");
            if (netWeight < 0)
                throw new DomainValidationException("NetWeight cannot be negative.");
            if (packageQuantity < 0)
                throw new DomainValidationException("PackageQuantity cannot be negative.");
            if (volume < 0)
                throw new DomainValidationException("Volume cannot be negative.");
            if (netWeight > grossWeight)
                throw new DomainValidationException("Net weight cannot exceed gross weight.");
        }
    }
}
