using TDM.Domain.Common;
using TDM.Domain.Exceptions;

namespace TDM.Domain.Entities
{
    public class ThroughTransportContainer : BaseEntity
    {
        public Guid ContainerId { get; private set; }
        public Guid? BillOfLadingId { get; private set; }
        public Guid ThroughTransportId { get; private set; }
        public ThroughTransport ThroughTransport { get; private set; } = null!;
        public Container Container { get; private set; } = null!;
        public ICollection<ThroughTransportContainerGood> ThroughTransportContainerGoods { get; private set; } = new List<ThroughTransportContainerGood>();

        private ThroughTransportContainer() { }

        public ThroughTransportContainer(
            Guid containerId,
            Guid? billOfLadingId = null)
        {
            SetProperty(
                containerId,
                billOfLadingId);
        }

        private void SetProperty(
            Guid containerId,
            Guid? billOfLadingId)
        {
            Validate(
                containerId);

            ContainerId = containerId;
            BillOfLadingId = billOfLadingId;
        }

        public void AddThroughTransportContainerGood(ThroughTransportContainerGood throughTransportContainerGood)
        {
            if (throughTransportContainerGood is null)
                throw new DomainValidationException("Through transport container good is required.");
            ThroughTransportContainerGoods.Add(throughTransportContainerGood);
        }

        private void Validate(
            Guid containerId)
        {
            if (containerId == Guid.Empty)
                throw new DomainValidationException("ContainerId is required.");
        }
    }
}
