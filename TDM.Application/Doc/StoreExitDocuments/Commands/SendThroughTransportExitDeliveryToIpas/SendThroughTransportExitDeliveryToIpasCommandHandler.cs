using AutoMapper;
using MediatR;
using TDM.Application.Doc.StoreExitDocuments.DTOs;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Enums;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.SendThroughTransportExitDeliveryToIpas
{
    public class SendThroughTransportExitDeliveryToIpasCommandHandler
        : IRequestHandler<SendThroughTransportExitDeliveryToIpasCommand, SendThroughTransportExitDeliveryResultDto>
    {
        private readonly IStoreExitDocumentRepository _repository;
        private readonly IStoreExitDocumentExternalService _externalService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SendThroughTransportExitDeliveryToIpasCommandHandler(
            IStoreExitDocumentRepository repository,
            IStoreExitDocumentExternalService externalService,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _repository = repository;
            _externalService = externalService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<SendThroughTransportExitDeliveryResultDto> Handle(
            SendThroughTransportExitDeliveryToIpasCommand request, CancellationToken cancellationToken)
        {
            var document = await _repository.GetForThroughTransportDeliveryAsync(request.StoreExitDocumentId, cancellationToken)
                ?? throw new NotFoundException("Store exit document");

            if (document.IpasDeliveryId.HasValue && document.IpasDeliveryId != Guid.Empty)
                throw new Exception("This store exit document has already been sent to IPAS.");

            if (string.IsNullOrWhiteSpace(document.VehicleNumber) || document.IssueDate == default)
                throw new Exception("Exit document vehicle number and issue date are required.");

            var operations = document.StoreReceiptOperations.ToList();
            if (operations.Count == 0)
                throw new Exception("The exit document has no receipt operations.");
            if (operations.Select(x => x.StoreReceiptHeadId).Distinct().Count() != 1)
                throw new Exception("A delivery must belong to one store receipt.");

            var firstOperation = operations[0];
            var receipt = firstOperation.StoreReceiptHead;
            if (!receipt.ThroughTransportId.HasValue || receipt.ThroughTransport == null)
                throw new Exception("The store receipt must be linked to a through transport.");
            if (receipt.ThroughTransport.TerminalCode != receipt.TerminalCode
                || receipt.ThroughTransport.CargoTypeId != receipt.CargoTypeId)
                throw new Exception("The through transport must have the same terminal and cargo type as the store receipt.");
            if (string.IsNullOrWhiteSpace(receipt.TerminalCode))
                throw new Exception("Terminal code is required.");
            if (receipt.CargoTypeId != CargoTypes.GeneralCargo && receipt.CargoTypeId != CargoTypes.Bulk && receipt.CargoTypeId != CargoTypes.Container)
                throw new Exception("Only general, bulk and container cargo are supported by this command.");


            var billOfLadingIds = (receipt.CargoTypeId == CargoTypes.Container
                ? receipt.ThroughTransport.ThroughTransportContainers.Select(x => x.BillOfLadingId)
                : receipt.ThroughTransport.ThroughTransportGoods.Select(x => x.BillOfLadingId))
                .Distinct().ToList();
            if (billOfLadingIds.Count != 1 || !billOfLadingIds[0].HasValue || billOfLadingIds[0] == Guid.Empty)
                throw new Exception("A through transport delivery must have one valid bill of lading.");

            var delivery = SendThroughTransportExitDeliveryToIpasRequestMapper.Map(document);
            var response = await _externalService.SendThroughTransportExitDeliveryToIpas(delivery, cancellationToken);
            if (response.IsSent)
            {
                document.SetIpasDelivery(response.IpasDeliveryId, null);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return _mapper.Map<SendThroughTransportExitDeliveryResultDto>(response);
        }
    }
}
