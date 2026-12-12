using TDM.Domain.Common;
using TDM.Domain.Exceptions;

namespace TDM.Domain.Entities
{
    public class ThroughTransportContainerGood : BaseEntity
    {
        public Guid CommodityId { get; private set; }
        public Guid PackageId { get; private set; }
        public string Description { get; private set; } = null!;
        public decimal Weight { get; private set; }
        public decimal PackageQuantity { get; private set; }
        public Guid ThroughTransportContainerId { get; private set; }
        public ThroughTransportContainer ThroughTransportContainer { get; private set; } = null!;
        public Commodity Commodity { get; private set; } = null!;
        public Package Package { get; private set; } = null!;

        private ThroughTransportContainerGood() { }

        public ThroughTransportContainerGood(
            Guid commodityId,
            Guid packageId,
            string description,
            decimal weight,
            decimal packageQuantity)
        {
            SetProperty(
                commodityId,
                packageId,
                description,
                weight,
                packageQuantity);
        }

        private void SetProperty(
            Guid commodityId,
            Guid packageId,
            string description,
            decimal weight,
            decimal packageQuantity)
        {
            Validate(
                commodityId,
                packageId,
                weight,
                packageQuantity);

            CommodityId = commodityId;
            PackageId = packageId;
            Description = description?.Trim() ?? string.Empty;
            Weight = weight;
            PackageQuantity = packageQuantity;
        }

        private void Validate(
            Guid commodityId,
            Guid packageId,
            decimal weight,
            decimal packageQuantity)
        {
            if (commodityId == Guid.Empty)
                throw new DomainValidationException("CommodityId is required.");
            if (packageId == Guid.Empty)
                throw new DomainValidationException("PackageId is required.");
            if (weight < 0)
                throw new DomainValidationException("Weight cannot be negative.");
            if (packageQuantity < 0)
                throw new DomainValidationException("PackageQuantity cannot be negative.");
        }
    }
}
