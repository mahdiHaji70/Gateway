using MediatR;
using System.Globalization;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.CreateStoreExitDocument
{
    public class CreateStoreExitDocumentCommandHandler
        : StoreExitDocumentHandlerBase, IRequestHandler<CreateStoreExitDocumentCommand, Guid>
    {
        private readonly IStoreReceiptHeadRepository _storeReceiptRepository;
        private readonly IStoreExitDocumentRepository _storeExitDocumentRepository;
        private readonly IDocumentSerialCounterRepository _serialCounterRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateStoreExitDocumentCommandHandler(
            IStoreReceiptHeadRepository storeReceiptRepository,
            IStoreExitDocumentRepository storeExitDocumentRepository,
            ICurrentUserService currentUserService,
            IUserTerminalRepository userTerminalRepository,
            IDocumentSerialCounterRepository serialCounterRepository,
            IUnitOfWork unitOfWork)
            : base(currentUserService, userTerminalRepository)
        {
            _storeReceiptRepository = storeReceiptRepository;
            _storeExitDocumentRepository = storeExitDocumentRepository;
            _serialCounterRepository = serialCounterRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateStoreExitDocumentCommand request, CancellationToken cancellationToken)
        {
            var terminalCode = await GetCurrentTerminalCodeAsync();

            var receipt = await _storeReceiptRepository.GetAsync(request.StoreReceiptId)
                ?? throw new NotFoundException("Store receipt");
            EnsureReceiptBelongsToTerminal(receipt.TerminalCode, terminalCode);

            var issuedStateId = await _storeExitDocumentRepository.GetStateIdByCodeAsync(
                StoreExitDocumentStateCode.Issued.ToString(), cancellationToken)
                ?? throw new NotFoundException("Store exit document state 'Issued'");

            var jalaliYear = new PersianCalendar().GetYear(request.Date);
            const DocumentSerialType serialType = DocumentSerialType.StoreExit;
            var serialPrefix = DocumentSerialTypeCode.ToCode(serialType);
            var counter = await _serialCounterRepository.GetNextCounterAsync(
                serialType, terminalCode, jalaliYear, cancellationToken);
            var serial = $"{serialPrefix}{terminalCode}{jalaliYear:D4}{counter.ToString(CultureInfo.InvariantCulture)}";

            var document = new StoreExitDocument(
                serial,
                request.VehicleNumber.Trim(),
                request.Date,
                request.LoadingPermitId,
                receipt.Id,
                issuedStateId,
                request.VoyageId);

            await _storeExitDocumentRepository.InsertAsync(document);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return document.Id;
        }
    }
}
