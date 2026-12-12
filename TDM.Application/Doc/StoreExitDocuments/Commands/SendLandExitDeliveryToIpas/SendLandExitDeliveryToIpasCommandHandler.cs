using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.SendLandExitDeliveryToIpas
{
    public class SendLandExitDeliveryToIpasCommandHandler
        : StoreExitDocumentHandlerBase,
          IRequestHandler<SendLandExitDeliveryToIpasCommand, SendLandExitDeliveryToIpasCommandResponse>
    {
        private readonly IStoreExitDocumentRepository _repository;
        private readonly IStoreExitDocumentExternalService _externalService;
        private readonly IUnitOfWork _unitOfWork;

        public SendLandExitDeliveryToIpasCommandHandler(
            IStoreExitDocumentRepository repository,
            IStoreExitDocumentExternalService externalService,
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository,
            IUnitOfWork unitOfWork)
            : base(currentUserService, userTerminalRepository)
        {
            _repository = repository;
            _externalService = externalService;
            _unitOfWork = unitOfWork;
        }

        public async Task<SendLandExitDeliveryToIpasCommandResponse> Handle(
            SendLandExitDeliveryToIpasCommand request,
            CancellationToken cancellationToken)
        {
            var terminalCode = await GetCurrentTerminalCodeAsync();
            var document = await _repository.GetForLandDeliveryAsync(request.StoreExitDocumentId, cancellationToken)
                ?? throw new NotFoundException("Store exit document");

            EnsureReceiptBelongsToTerminal(
                document.StoreReceiptHead?.TerminalCode, terminalCode);

            if (document.StoreExitDocumentState.Code != StoreExitDocumentStateCode.Validated.ToString())
                throw new DomainValidationException("Only validated store exit documents can be sent to IPAS.");
            if (document.IpasDeliveryId.HasValue && document.IpasDeliveryId != Guid.Empty)
                throw new DomainValidationException("This store exit document has already been sent to IPAS.");
            if (!document.LoadingPermitId.HasValue || document.LoadingPermitId == Guid.Empty)
                throw new DomainValidationException("The exit document has no loading permit.");
            if (string.IsNullOrWhiteSpace(document.VehicleNumber) || document.IssueDate == default)
                throw new DomainValidationException("Exit document vehicle number and issue date are required.");

            var operations = document.StoreReceiptOperations.ToList();
            if (operations.Count == 0)
                throw new DomainValidationException("The exit document has no receipt operations.");
            if (operations.Select(x => new { x.StoreReceiptHeadId, x.StoreId }).Distinct().Count() != 1)
                throw new DomainValidationException("A delivery must belong to one store receipt and storage area.");

            var firstOperation = operations[0];
            var receipt = firstOperation.StoreReceiptHead;
            if (string.IsNullOrWhiteSpace(receipt.TerminalCode) || string.IsNullOrWhiteSpace(firstOperation.Store.Code))
                throw new DomainValidationException("Terminal and storage area codes are required.");
            if (receipt.CargoTypeId != CargoTypes.GeneralCargo
                && receipt.CargoTypeId != CargoTypes.Bulk
                && receipt.CargoTypeId != CargoTypes.Container)
                throw new DomainValidationException("Only general, bulk and container cargo are supported by this command.");

            var delivery = SendLandExitDeliveryToIpasRequestMapper.Map(document);
            var response = await _externalService.SendLandExitDeliveryToIpas(delivery, cancellationToken);
            if (response.IsSent && response.IpasDeliveryId.HasValue)
            {
                document.SetIpasDelivery(response.IpasDeliveryId.Value, response.IpasDeliverySerialNo);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return response;
        }
    }
}
