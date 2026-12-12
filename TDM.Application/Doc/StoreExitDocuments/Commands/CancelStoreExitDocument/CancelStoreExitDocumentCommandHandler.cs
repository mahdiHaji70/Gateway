using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.CancelStoreExitDocument
{
    public class CancelStoreExitDocumentCommandHandler
        : StoreExitDocumentHandlerBase, IRequestHandler<CancelStoreExitDocumentCommand>
    {
        private readonly IStoreExitDocumentRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CancelStoreExitDocumentCommandHandler(
            IStoreExitDocumentRepository repository,
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository,
            IUnitOfWork unitOfWork)
            : base(currentUserService, userTerminalRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(CancelStoreExitDocumentCommand request, CancellationToken cancellationToken)
        {
            var terminalCode = await GetCurrentTerminalCodeAsync();
            var document = await _repository.GetForValidationAsync(request.StoreExitDocumentId, cancellationToken)
                ?? throw new NotFoundException("Store exit document");

            EnsureReceiptBelongsToTerminal(
                document.StoreReceiptHead?.TerminalCode, terminalCode);

            if (document.IpasDeliveryId.HasValue && document.IpasDeliveryId != Guid.Empty)
                throw new DomainValidationException("A store exit document already sent to IPAS cannot be cancelled.");
            if (document.StoreExitDocumentState.Code != StoreExitDocumentStateCode.Issued.ToString()
                && document.StoreExitDocumentState.Code != StoreExitDocumentStateCode.Validated.ToString())
                throw new DomainValidationException("Only issued or validated store exit documents can be cancelled.");

            var cancelledStateId = await _repository.GetStateIdByCodeAsync(
                StoreExitDocumentStateCode.Cancelled.ToString(), cancellationToken)
                ?? throw new NotFoundException("Store exit document state 'Cancelled'");
            document.Cancel(cancelledStateId);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
