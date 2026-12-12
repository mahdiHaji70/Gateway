using TDM.Domain.Common;
using TDM.Domain.Exceptions;

namespace TDM.Domain.Entities
{
    public class StoreExitDocument : BaseEntity
    {
        private readonly List<StoreReceiptOperation> _storeReceiptOperations = [];

        public string Serial { get; private set; } = string.Empty;
        public string VehicleNumber { get; private set; } = string.Empty;
        public DateTime IssueDate { get; private set; }
        public Guid? LoadingPermitId { get; private set; }
        public Guid StoreReceiptHeadId { get; private set; }
        public StoreReceiptHead StoreReceiptHead { get; private set; } = null!;
        public Guid StoreExitDocumentStateId { get; private set; }
        public StoreExitDocumentState StoreExitDocumentState { get; private set; } = null!;
        public Guid? VoyageId { get; private set; }
        public Voyage? Voyage { get; private set; }

        public Guid? IpasDeliveryId { get; private set; }
        public int? IpasDeliverySerialNo { get; private set; }
        public Guid? IpasVesselLoadingId { get; set; }


        public IReadOnlyCollection<StoreReceiptOperation> StoreReceiptOperations => _storeReceiptOperations.AsReadOnly();

        private StoreExitDocument()
        {
        }

        public StoreExitDocument(
            string serial,
            string vehicleNumber,
            DateTime issueDate,
            Guid loadingPermitId,
            Guid storeReceiptHeadId,
            Guid storeExitDocumentStateId,
            Guid? voyageId = null)
        {
            SetProperties(
                serial,
                vehicleNumber,
                issueDate,
                loadingPermitId,
                storeReceiptHeadId,
                storeExitDocumentStateId,
                voyageId);
        }

        public void Update(
            string vehicleNumber,
            DateTime issueDate,
            Guid loadingPermitId)
        {
            SetProperties(
                Serial,
                vehicleNumber,
                issueDate,
                loadingPermitId,
                StoreReceiptHeadId,
                StoreExitDocumentStateId,
                VoyageId);
        }

        public void AddOperation(StoreReceiptOperation operation)
        {
            ArgumentNullException.ThrowIfNull(operation);

            if (operation.StoreReceiptHeadId != StoreReceiptHeadId)
                throw new DomainValidationException(
                    "The operation must belong to the same store receipt as the store exit document.");

            if (_storeReceiptOperations.Contains(operation))
                return;

            operation.AttachToStoreExitDocument(this);
            _storeReceiptOperations.Add(operation);
        }

        public void MarkValidated(Guid stateId)
        {
            if (stateId == Guid.Empty)
                throw new DomainValidationException("Validated state is required.");

            StoreExitDocumentStateId = stateId;
        }

        public void Cancel(Guid stateId)
        {
            if (stateId == Guid.Empty)
                throw new DomainValidationException("Cancelled state is required.");
            if (IpasDeliveryId.HasValue)
                throw new DomainValidationException("A store exit document already sent to IPAS cannot be cancelled.");

            StoreExitDocumentStateId = stateId;
        }

        public void SetIpasDelivery(Guid deliveryId, int? deliverySerialNo)
        {
            if (deliveryId == Guid.Empty)
                throw new DomainValidationException("IPAS delivery ID is required.");

            IpasDeliveryId = deliveryId;
            IpasDeliverySerialNo = deliverySerialNo;
        }

        private void SetProperties(
            string serial,
            string vehicleNumber,
            DateTime issueDate,
            Guid loadingPermitId,
            Guid storeReceiptHeadId,
            Guid storeExitDocumentStateId,
            Guid? voyageId)
        {
            Validate(serial, vehicleNumber, issueDate, loadingPermitId, storeReceiptHeadId, storeExitDocumentStateId);

            Serial = serial;
            VehicleNumber = vehicleNumber;
            IssueDate = issueDate;
            LoadingPermitId = loadingPermitId;
            StoreReceiptHeadId = storeReceiptHeadId;
            StoreExitDocumentStateId = storeExitDocumentStateId;
            VoyageId = voyageId;
        }

        private static void Validate(
            string serial,
            string vehicleNumber,
            DateTime issueDate,
            Guid loadingPermitId,
            Guid storeReceiptHeadId,
            Guid storeExitDocumentStateId)
        {
            if (string.IsNullOrWhiteSpace(serial))
                throw new DomainValidationException("Store exit document serial is required.");
            if (string.IsNullOrWhiteSpace(vehicleNumber))
                throw new DomainValidationException("Vehicle number is required.");
            if (issueDate == default)
                throw new DomainValidationException("Issue date is required.");
            if (loadingPermitId == Guid.Empty)
                throw new DomainValidationException("Loading permit is required.");
            if (storeReceiptHeadId == Guid.Empty)
                throw new DomainValidationException("Store receipt is required.");
            if (storeExitDocumentStateId == Guid.Empty)
                throw new DomainValidationException("Store exit document state is required.");
        }
    }
}
