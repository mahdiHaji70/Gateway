using System;
using System.Collections.Generic;
using System.Text;
using TDM.Domain.Enums;
using TDM.Domain.Common;
using TDM.Domain.Exceptions;

namespace TDM.Domain.Entities
{
    public class StoreReceiptHead : BaseEntity
    {
        private readonly List<StoreReceiptParent> _parents = [];
        private readonly List<StoreReceiptGood> _storeReceiptGoods = [];
        private readonly List<StoreReceiptContainer> _storeReceiptContainers = [];
        private readonly List<StoreReceiptOperation> _storeReceiptOperations = [];
        private readonly List<StoreExitDocument> _storeExitDocuments = [];

        public string? SourceWarehouseReceiptNos { get; private set; }
        public Guid StoreReceiptStatusId { get; private set; } = StoreReceiptStatuses.Active;
        public StoreReceiptState StoreReceiptStatus { get; private set; } = null!;
        public IReadOnlyCollection<StoreReceiptParent> Parents => _parents.AsReadOnly();

        public Guid? IpasStoreReceiptRevisionId { get; private set; }
        public Guid? IpasStoreReceiptDimensionsRevisionId { get; private set; }

        public Guid IPASStoreReceiptId { get; private set; }
        public string TerminalCode { get; private set; }
        public string IPASStoreReceiptNo { get; private set; }
        public DateTime IssueDate { get; private set; }
        public Guid ConsigneeId { get; private set; }
        public Company Consignee { get; private set; }
        public Guid ConsigneeRepId { get; private set; }
        public Company ConsigneeRep { get; private set; }
        public Guid CargoTypeId { get; private set; }
        public CargoType CargoType { get; private set; }
        public DateTime FirstDischargeDate { get; private set; }
        public string CreatorName { get; private set; }
        public Guid TrafficId { get; private set; }
        public Traffic Traffic { get; private set; }
        public Guid StoreReceiptStateId { get; private set; }
        public StoreReceiptState StoreReceiptState { get; private set; }
        public Guid? RequestId { get; private set; }
        public string VoyageNoticeNo { get; private set; }
        public Guid ArrivalTypeId { get; private set; }
        public ArrivalType ArrivalType { get; private set; }
        public Guid? DeclarationId { get; private set; }
        public Declaration? Declaration { get; private set; }
        public Guid? ThroughTransportId { get; private set; }
        public ThroughTransport? ThroughTransport { get; private set; }
        public Guid? ManifestItemId { get; private set; }
        public ManifestItem? ManifestItem { get; private set; }
        public IReadOnlyCollection<StoreReceiptGood> StoreReceiptGoods
         => _storeReceiptGoods.AsReadOnly();

        public IReadOnlyCollection<StoreReceiptContainer> StoreReceiptContainers
            => _storeReceiptContainers.AsReadOnly();

        public IReadOnlyCollection<StoreReceiptOperation> StoreReceiptOperations
            => _storeReceiptOperations.AsReadOnly();

        public IReadOnlyCollection<StoreExitDocument> StoreExitDocuments
            => _storeExitDocuments.AsReadOnly();

        protected StoreReceiptHead()
        {
        }

        public StoreReceiptHead(
            Guid ipasStoreReceiptId,
            string terminalCode,
            string ipasStoreReceiptNo,
            DateTime issueDate,
            Guid consigneeId,
            Guid consigneeRepId,
            Guid cargoTypeId,
            DateTime firstDischargeDate,
            string creatorName,
            Guid trafficId,
            Guid storeReceiptStateId,
            Guid? requestId,
            string voyageNoticeNo,
            Guid arrivalTypeId,
            Guid? declarationId,
            Guid? manifestItemId,
            Guid? throughTransportId = null)
        {
            Id = Guid.NewGuid();
            SetProperty(
                ipasStoreReceiptId,
                terminalCode,
                ipasStoreReceiptNo,
                issueDate,
                consigneeId,
                consigneeRepId,
                cargoTypeId,
                firstDischargeDate,
                creatorName,
                trafficId,
                storeReceiptStateId,
                requestId,
                voyageNoticeNo,
                arrivalTypeId,
                declarationId,
                manifestItemId,
                throughTransportId);
        }

        public void SetOrigin(
            Guid storeReceiptStatusId,
            string? sourceWarehouseReceiptNos,
            IEnumerable<StoreReceiptHead> parents)
        {
            if (!StoreReceiptStatuses.IsValid(storeReceiptStatusId))
                throw new DomainValidationException("Invalid store receipt status.");
            var parentList = parents.GroupBy(x => x.Id).Select(x => x.First()).ToList();
            if (parentList.Any(x => x.Id == Guid.Empty || x == this
                || (IPASStoreReceiptId != Guid.Empty && x.IPASStoreReceiptId == IPASStoreReceiptId)
                || x.IPASStoreReceiptNo == IPASStoreReceiptNo))
                throw new DomainValidationException("A store receipt cannot be its own parent.");
            if (parentList.Any(x => x.TerminalCode != TerminalCode))
                throw new DomainValidationException("Parent receipts must belong to the same terminal.");
            if (parentList.Count > 0 && storeReceiptStatusId == StoreReceiptStatuses.Active)
                throw new DomainValidationException("A derived receipt must specify the parent receipt status.");
            if (storeReceiptStatusId != StoreReceiptStatuses.Active && storeReceiptStatusId != StoreReceiptStatuses.Renamed
                && parentList.Count == 0)
                throw new DomainValidationException("Parent receipts are required for this receipt status.");
            if (storeReceiptStatusId != StoreReceiptStatuses.Consolidated && parentList.Count > 1)
                throw new DomainValidationException("Only consolidation can have multiple parent receipts.");

            SourceWarehouseReceiptNos = sourceWarehouseReceiptNos;
            _parents.Clear();
            foreach (var parent in parentList)
                _parents.Add(new StoreReceiptParent(this, parent));
        }

        public void SetIpasRevisionReceived(Guid revisionId)
        {
            if (revisionId == Guid.Empty)
                throw new DomainValidationException("IPAS receipt revision id is required.");
            IpasStoreReceiptRevisionId = revisionId;
            SetUpdatedAudit();
        }

        public void SetIpasDimensionsRevisionReceived(Guid revisionId)
        {
            if (revisionId == Guid.Empty)
                throw new DomainValidationException("IPAS receipt dimensions revision id is required.");
            IpasStoreReceiptDimensionsRevisionId = revisionId;
            SetUpdatedAudit();
        }

        public void SetRevisionOrigin(StoreReceiptHead parent)
        {
            if (parent.Id == Guid.Empty || parent.Id == Id)
                throw new DomainValidationException("Invalid parent store receipt.");
            if (parent.TerminalCode != TerminalCode)
                throw new DomainValidationException("Parent receipt must belong to the same terminal.");
            if (parent.StoreReceiptStatusId != StoreReceiptStatuses.Active)
                throw new DomainValidationException("Only an active store receipt can be revised.");
            if (DeclarationId != parent.DeclarationId || ManifestItemId != parent.ManifestItemId
                || ThroughTransportId != parent.ThroughTransportId)
                throw new DomainValidationException("A revised receipt must refer to the same source document.");

            SourceWarehouseReceiptNos = parent.IPASStoreReceiptNo;
            _parents.Clear();
            _parents.Add(new StoreReceiptParent(this, parent));
            parent.MarkAsParent(StoreReceiptStatuses.Revised);
        }

        public void MarkAsParent(Guid storeReceiptStatusId)
        {
            if (!StoreReceiptStatuses.IsValid(storeReceiptStatusId) || storeReceiptStatusId == StoreReceiptStatuses.Active)
                throw new DomainValidationException("Invalid parent receipt status.");

            StoreReceiptStatusId = storeReceiptStatusId;
            SetUpdatedAudit();
        }

        public void Update(
            string terminalCode,
            string ipasStoreReceiptNo,
            DateTime issueDate,
            Guid consigneeId,
            Guid consigneeRepId,
            Guid cargoTypeId,
            DateTime firstDischargeDate,
            string creatorName,
            Guid trafficId,
            Guid storeReceiptStateId,
            Guid? requestId,
            string voyageNoticeNo,
            Guid arrivalTypeId,
            Guid? declarationId,
            Guid? manifestItemId)
        {
            SetProperty(
                IPASStoreReceiptId,
                terminalCode,
                ipasStoreReceiptNo,
                issueDate,
                consigneeId,
                consigneeRepId,
                cargoTypeId,
                firstDischargeDate,
                creatorName,
                trafficId,
                storeReceiptStateId,
                requestId,
                voyageNoticeNo,
                arrivalTypeId,
                declarationId,
                manifestItemId,
                ThroughTransportId);
        }

        private void SetProperty(
            Guid ipasStoreReceiptId,
            string terminalCode,
            string ipasStoreReceiptNo,
            DateTime issueDate,
            Guid consigneeId,
            Guid consigneeRepId,
            Guid cargoTypeId,
            DateTime firstDischargeDate,
            string creatorName,
            Guid trafficId,
            Guid storeReceiptStateId,
            Guid? requestId,
            string voyageNoticeNo,
            Guid arrivalTypeId,
            Guid? declarationId,
            Guid? manifestItemId,
            Guid? throughTransportId)
        {
            Validate(
                terminalCode,
                ipasStoreReceiptNo,
                issueDate,
                consigneeId,
                consigneeRepId,
                cargoTypeId,
                creatorName,
                trafficId,
                storeReceiptStateId,
                voyageNoticeNo,
                arrivalTypeId,
                declarationId,
                manifestItemId);

            IPASStoreReceiptId = ipasStoreReceiptId;
            TerminalCode = terminalCode;
            IPASStoreReceiptNo = ipasStoreReceiptNo;
            IssueDate = issueDate;
            ConsigneeId = consigneeId;
            ConsigneeRepId = consigneeRepId;
            CargoTypeId = cargoTypeId;
            FirstDischargeDate = firstDischargeDate;
            CreatorName = creatorName;
            TrafficId = trafficId;
            StoreReceiptStateId = storeReceiptStateId;
            RequestId = requestId;
            VoyageNoticeNo = voyageNoticeNo ?? string.Empty;
            ArrivalTypeId = arrivalTypeId;
            DeclarationId = declarationId;
            ManifestItemId = manifestItemId;
            ThroughTransportId = throughTransportId;
        }

        private void Validate(
            string terminalCode,
            string ipasStoreReceiptNo,
            DateTime issueDate,
            Guid consigneeId,
            Guid consigneeRepId,
            Guid cargoTypeId,
            string creatorName,
            Guid trafficId,
            Guid storeReceiptStateId,
            string voyageNoticeNo,
            Guid arrivalTypeId,
            Guid? declarationId,
            Guid? manifestItemId)
        {
            if (string.IsNullOrWhiteSpace(terminalCode))
                throw new DomainValidationException("Terminal code is required.");

            if (string.IsNullOrWhiteSpace(ipasStoreReceiptNo))
                throw new DomainValidationException("IPAS Store Receipt No is required.");

            if (issueDate == default)
                throw new DomainValidationException("Issue date is required.");

            if (consigneeId == Guid.Empty)
                throw new DomainValidationException("Consignee is required.");

            if (consigneeRepId == Guid.Empty)
                throw new DomainValidationException("Consignee representative is required.");

            if (cargoTypeId == Guid.Empty)
                throw new DomainValidationException("Cargo type is required.");

            if (trafficId == Guid.Empty)
                throw new DomainValidationException("Traffic is required.");

            if (storeReceiptStateId == Guid.Empty)
                throw new DomainValidationException("Store receipt state is required.");

           // if (arrivalTypeId == Guid.Empty)
             //   throw new DomainValidationException("Arrival type is required.");

            if (!declarationId.HasValue && !manifestItemId.HasValue)
                throw new DomainValidationException("Either DeclarationId or ManifestItemId must be provided.");
        }
        public StoreReceiptGood AddGood(
                    Guid commodityId,
                    Guid packageId,
                    string brandName,
                    bool noBrandName,
                    decimal packNB,
                    decimal grossWeight,
                    decimal netWeight,
                    decimal volume,
                    string remark,
                    bool isHeavy,
                    bool isNonPalletized,
                    bool isDamaged,
                    bool isVoluminous,
                    bool isDangerous,
                    bool dangerousNotNoticed,
                    string dangerousCode,
                    string classification,
                    decimal ignitionTemperature,
                    string ignitionTemperatureUnit)
        {
            var good = new StoreReceiptGood(
                Id,
                commodityId,
                packageId,
                brandName,
                noBrandName,
                packNB,
                grossWeight,
                netWeight,
                volume,
                remark,
                isHeavy,
                isNonPalletized,
                isDamaged,
                isVoluminous,
                isDangerous,
                dangerousNotNoticed,
                dangerousCode,
                classification,
                ignitionTemperature,
                ignitionTemperatureUnit);

            _storeReceiptGoods.Add(good);

            return good;
        }

        public StoreReceiptContainer AddContainer(
                                    Guid containerId,
                                    string sealNumber,
                                    string remark,
                                    string dangerousCode,
                                    string classification,
                                    decimal ignitionTemperature,
                                    string ignitionTemperatureUnit)
        {
            var container = new StoreReceiptContainer(
                Id,
                containerId,
                sealNumber,
                remark,
                dangerousCode,
                classification,
                ignitionTemperature,
                ignitionTemperatureUnit);

            _storeReceiptContainers.Add(container);

            return container;
        }

        public StoreReceiptOperation AddOperation(
            Guid? parentId,
            Guid? storeReceiptContainerId,
            Guid operationTypeId,
            Guid serviceId,
            Guid storeId,
            DateTime date,
            long packNb,
            decimal weight,
            decimal volume,
            bool isNonPalletized,
            bool isDamaged,
            bool isVoluminous,
            bool isDangerous,
            string dangerousCode,
            string classification,
            decimal ignitionTemperature,
            string ignitionTemperatureUnit,
            decimal unitWeight,
            Guid? storeReceiptGoodId = null,
            decimal? width = null,
            decimal? height = null,
            decimal? length = null)
        {
            var operation = new StoreReceiptOperation(
                parentId,
                Id,
                storeReceiptContainerId,
                operationTypeId,
                serviceId,
                storeId,
                date,
                packNb,
                weight,
                volume,
                isNonPalletized,
                isDamaged,
                isVoluminous,
                isDangerous,
                dangerousCode,
                classification,
                ignitionTemperature,
                ignitionTemperatureUnit,
                unitWeight,
                storeReceiptGoodId,
                width,
                height,
                length);

            _storeReceiptOperations.Add(operation);

            return operation;
        }


    }
}
