using TDM.Domain.Common;
using TDM.Domain.Exceptions;
using TDM.Domain.Enums;

namespace TDM.Domain.Entities
{
    public class ThroughTransport : BaseEntity
    {
        public Guid? ManifestItemId { get; private set; }
        public ManifestItem? ManifestItem { get; private set; }
        public Guid? DeclarationId { get; private set; }
        public Declaration? Declaration { get; private set; }
        public string TerminalCode { get; private set; } = null!;
        public Guid IpasThroughTransportId { get; private set; }
        public string No { get; private set; } = null!;
        public Guid CargoTypeId { get; private set; }
        public CargoType CargoType { get; private set; } = null!;
        public Guid CargoOwnerId { get; private set; }
        public Guid? CargoOwnerRepId { get; private set; }
        public Guid ArrivalTypeId { get; private set; }
        public Guid? CountryOriginId { get; private set; }
        public Guid? CityOriginId { get; private set; }
        public Guid? CountryDestinationId { get; private set; }
        public string Port { get; private set; } = null!;
        public DateTime IssueDate { get; private set; }
        public DateTime FromDate { get; private set; }
        public DateTime ToDate { get; private set; }
        public string CustomsProcedureCode { get; private set; } = null!;
        public string CustomsProcedure { get; private set; } = null!;
        public Guid? VoyageId { get; private set; }
        public Voyage? Voyage { get; private set; }
        public Guid? VoyageShippingAgentId { get; private set; }
        public Company? VoyageShippingAgent { get; private set; }
        public Company CargoOwner { get; private set; } = null!;
        public Company? CargoOwnerRep { get; private set; }
        public ArrivalType ArrivalType { get; private set; } = null!;
        public Country? CountryOrigin { get; private set; }
        public City? CityOrigin { get; private set; }
        public Country? CountryDestination { get; private set; }
        public ICollection<ThroughTransportGood> ThroughTransportGoods { get; private set; } = new List<ThroughTransportGood>();
        public ICollection<ThroughTransportContainer> ThroughTransportContainers { get; private set; } = new List<ThroughTransportContainer>();

        private ThroughTransport() { }

        public ThroughTransport(
            string terminalCode,
            Guid ipasThroughTransportId,
            string no,
            Guid cargoTypeId,
            Guid cargoOwnerId,
            Guid? cargoOwnerRepId,
            Guid arrivalTypeId,
            Guid? countryOriginId,
            Guid? cityOriginId,
            Guid? countryDestinationId,
            string port,
            DateTime issueDate,
            DateTime fromDate,
            DateTime toDate,
            string customsProcedureCode,
            string customsProcedure,
            Guid? voyageId,
            Guid? voyageShippingAgentId,
            Guid? manifestItemId = null,
            Guid? declarationId = null)
        {
            SetProperty(
                terminalCode,
                ipasThroughTransportId,
                no,
                cargoTypeId,
                cargoOwnerId,
                cargoOwnerRepId,
                arrivalTypeId,
                countryOriginId,
                cityOriginId,
                countryDestinationId,
                port,
                issueDate,
                fromDate,
                toDate,
                customsProcedureCode,
                customsProcedure,
                voyageId,
                voyageShippingAgentId,
                manifestItemId,
                declarationId);
        }

        private void SetProperty(
            string terminalCode,
            Guid ipasThroughTransportId,
            string no,
            Guid cargoTypeId,
            Guid cargoOwnerId,
            Guid? cargoOwnerRepId,
            Guid arrivalTypeId,
            Guid? countryOriginId,
            Guid? cityOriginId,
            Guid? countryDestinationId,
            string port,
            DateTime issueDate,
            DateTime fromDate,
            DateTime toDate,
            string customsProcedureCode,
            string customsProcedure,
            Guid? voyageId,
            Guid? voyageShippingAgentId,
            Guid? manifestItemId,
            Guid? declarationId)
        {
            Validate(
                terminalCode,
                ipasThroughTransportId,
                no,
                cargoTypeId,
                cargoOwnerId,
                cargoOwnerRepId,
                arrivalTypeId,
                issueDate,
                fromDate,
                toDate,
                voyageId,
                voyageShippingAgentId,
                manifestItemId,
                declarationId);

            ManifestItemId = manifestItemId;
            DeclarationId = declarationId;
            TerminalCode = terminalCode?.Trim() ?? string.Empty;
            IpasThroughTransportId = ipasThroughTransportId;
            No = no?.Trim() ?? string.Empty;
            CargoTypeId = cargoTypeId;
            CargoOwnerId = cargoOwnerId;
            CargoOwnerRepId = cargoOwnerRepId;
            ArrivalTypeId = arrivalTypeId;
            CountryOriginId = countryOriginId;
            CityOriginId = cityOriginId;
            CountryDestinationId = countryDestinationId;
            Port = port?.Trim() ?? string.Empty;
            IssueDate = issueDate;
            FromDate = fromDate;
            ToDate = toDate;
            CustomsProcedureCode = customsProcedureCode?.Trim() ?? string.Empty;
            CustomsProcedure = customsProcedure?.Trim() ?? string.Empty;
            VoyageId = voyageId;
            VoyageShippingAgentId = voyageShippingAgentId;
        }

        public void AddThroughTransportGood(ThroughTransportGood throughTransportGood)
        {
            if (throughTransportGood is null)
                throw new DomainValidationException("Through transport good is required.");
            if (CargoTypeId == CargoTypes.Container)
                throw new DomainValidationException("Container cargo cannot contain non-container goods.");
            ThroughTransportGoods.Add(throughTransportGood);
        }

        public void AddThroughTransportContainer(ThroughTransportContainer throughTransportContainer)
        {
            if (throughTransportContainer is null)
                throw new DomainValidationException("Through transport container is required.");
            if (CargoTypeId != CargoTypes.Container)
                throw new DomainValidationException("Only container cargo can contain containers.");
            ThroughTransportContainers.Add(throughTransportContainer);
        }

        public void SetDeclaration(Declaration declaration)
        {
            if (declaration == null || declaration.Id == Guid.Empty)
                throw new DomainValidationException("Declaration is required.");
            if (ManifestItemId.HasValue)
                throw new DomainValidationException("A through transport cannot reference both a manifest item and a declaration.");
            if (DeclarationId.HasValue && DeclarationId != declaration.Id)
                throw new DomainValidationException("A different declaration has already been assigned.");
            if (declaration.TerminalCode.Trim() != TerminalCode || declaration.ConsigneeId != CargoOwnerId
                || !string.Equals(declaration.Number.Trim(), No, StringComparison.OrdinalIgnoreCase))
                throw new DomainValidationException("The declaration must match the agreement number, terminal, and cargo owner.");

            DeclarationId = declaration.Id;
            Declaration = declaration;
        }

        private void Validate(
            string terminalCode,
            Guid ipasThroughTransportId,
            string no,
            Guid cargoTypeId,
            Guid cargoOwnerId,
            Guid? cargoOwnerRepId,
            Guid arrivalTypeId,
            DateTime issueDate,
            DateTime fromDate,
            DateTime toDate,
            Guid? voyageId,
            Guid? voyageShippingAgentId,
            Guid? manifestItemId,
            Guid? declarationId)
        {
            if (manifestItemId == Guid.Empty || declarationId == Guid.Empty)
                throw new DomainValidationException("Source document IDs cannot be empty.");
            if (manifestItemId.HasValue && declarationId.HasValue)
                throw new DomainValidationException("A through transport cannot reference both a manifest item and a declaration.");

            if (string.IsNullOrWhiteSpace(terminalCode))
                throw new DomainValidationException("TerminalCode is required.");
            if (ipasThroughTransportId == Guid.Empty)
                throw new DomainValidationException("IpasThroughTransportId is required.");
            if (string.IsNullOrWhiteSpace(no))
                throw new DomainValidationException("No is required.");
            if (cargoTypeId != CargoTypes.GeneralCargo && cargoTypeId != CargoTypes.Bulk && cargoTypeId != CargoTypes.Container)
                throw new DomainValidationException("Invalid cargo type.");
            if (cargoOwnerId == Guid.Empty)
                throw new DomainValidationException("CargoOwnerId is required.");
            if (cargoOwnerRepId == Guid.Empty)
                throw new DomainValidationException("CargoOwnerRepId cannot be empty.");
            if (arrivalTypeId == Guid.Empty)
                throw new DomainValidationException("ArrivalTypeId is required.");
            if (voyageId == Guid.Empty || (manifestItemId.HasValue && !voyageId.HasValue))
                throw new DomainValidationException("VoyageId is required.");
            if (voyageShippingAgentId == Guid.Empty
                || ((voyageId.HasValue || manifestItemId.HasValue) && !voyageShippingAgentId.HasValue))
                throw new DomainValidationException("VoyageShippingAgentId is required.");
            if (issueDate == default)
                throw new DomainValidationException("IssueDate is required.");
            if (fromDate == default)
                throw new DomainValidationException("FromDate is required.");
            if (toDate == default)
                throw new DomainValidationException("ToDate is required.");
            if (toDate < fromDate)
                throw new DomainValidationException("To date cannot be earlier than from date.");
        }
    }
}
