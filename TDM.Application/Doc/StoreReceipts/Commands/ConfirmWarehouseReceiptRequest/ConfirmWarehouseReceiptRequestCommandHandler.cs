using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Doc.StoreReceipts.DTOs;

namespace TDM.Application.Doc.StoreReceipts.Commands.ConfirmWarehouseReceiptRequest
{
    public class ConfirmWarehouseReceiptRequestCommandHandler : IRequestHandler<ConfirmWarehouseReceiptRequestCommand, bool>
    {
        private readonly IStoreReceiptExternalService _externalService;

        public ConfirmWarehouseReceiptRequestCommandHandler(IStoreReceiptExternalService externalService)
        {
            _externalService = externalService;
        }

        public async Task<bool> Handle(ConfirmWarehouseReceiptRequestCommand request, CancellationToken cancellationToken)
        {
            var dto = new WarehouseReceiptRequestConfirmationDto
            {
                TerminalCode = request.TerminalCode,
                RequestId = request.RequestId,
                IsApproved = request.IsApproved,
                Description = request.Description
            };
            return await _externalService.ConfirmWarehouseReceiptRequest(dto, cancellationToken);
        }
    }
}
