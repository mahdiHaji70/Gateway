using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Enums;
using TDM.Domain.Exceptions;

namespace TDM.Application.Doc.StoreReceipts.Commands.SendStoreReceiptDimensionsRevisionToIpas
{
    public class SendStoreReceiptDimensionsRevisionToIpasCommandHandler : IRequestHandler<SendStoreReceiptDimensionsRevisionToIpasCommand, Guid>
    {
        private readonly IStoreReceiptHeadRepository _repository;
        private readonly IStoreReceiptExternalService _externalService;
        private readonly IUnitOfWork _unitOfWork;

        public SendStoreReceiptDimensionsRevisionToIpasCommandHandler(
            IStoreReceiptHeadRepository repository,
            IStoreReceiptExternalService externalService,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _externalService = externalService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(SendStoreReceiptDimensionsRevisionToIpasCommand request, CancellationToken cancellationToken)
        {
            var receipt = await _repository.GetForRevisionSubmissionAsync(request.StoreReceiptId, cancellationToken)
                ?? throw new NotFoundException($"Store receipt with id '{request.StoreReceiptId}'");
            if (receipt.StoreReceiptStatusId != StoreReceiptStatuses.Active || receipt.Parents.Count != 1)
                throw new DomainValidationException("Only an active revised receipt with one parent can be submitted.");
            var parentId = receipt.Parents.Single().ParentStoreReceiptHeadId;
            var parent = await _repository.GetForRevisionSubmissionAsync(parentId, cancellationToken)
                ?? throw new NotFoundException($"Parent store receipt with id '{parentId}'");
            if (parent.StoreReceiptStatusId != StoreReceiptStatuses.Revised)
                throw new DomainValidationException("The previous receipt must have revised status before submission.");
            if (parent.TerminalCode != receipt.TerminalCode || parent.IPASStoreReceiptId != receipt.IPASStoreReceiptId
                || parent.IPASStoreReceiptNo != receipt.IPASStoreReceiptNo)
                throw new DomainValidationException("The receipt and its previous version must identify the same IPAS receipt.");

            if (receipt.IpasStoreReceiptDimensionsRevisionId.HasValue)
                return receipt.IpasStoreReceiptDimensionsRevisionId.Value;

            var payload = SendStoreReceiptDimensionsRevisionToIpasMapper.Map(receipt, parent, request.Date, request.Remark);
            var revisionId = await _externalService.SendStoreReceiptDimensionsRevisionToIpas(payload, cancellationToken);
            receipt.SetIpasDimensionsRevisionReceived(revisionId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return revisionId;
        }
    }
}
