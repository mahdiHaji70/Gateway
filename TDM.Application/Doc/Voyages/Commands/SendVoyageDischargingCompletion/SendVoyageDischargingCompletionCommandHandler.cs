using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;

namespace TDM.Application.Doc.Voyages.Commands.SendVoyageDischargingCompletion
{
    public class SendVoyageDischargingCompletionCommandHandler : IRequestHandler<SendVoyageDischargingCompletionCommand, bool>
    {
        private readonly IVoyageRepository _repository;
        private readonly IVoyageExternalService _externalService;

        public SendVoyageDischargingCompletionCommandHandler(IVoyageRepository repository, IVoyageExternalService externalService)
        {
            _repository = repository;
            _externalService = externalService;
        }

        public async Task<bool> Handle(SendVoyageDischargingCompletionCommand request, CancellationToken cancellationToken)
        {
            var voyage = await _repository.GetAsync(request.VoyageId)
                ?? throw new NotFoundException("Voyage");

            if (string.IsNullOrWhiteSpace(voyage.NoticeNo))
                throw new Exception("Voyage notice number is required.");

            var completionRequest = SendVoyageDischargingCompletionRequestMapper.Map(voyage, request.TerminalCode);
            return await _externalService.SendVoyageDischargingCompletion(completionRequest, cancellationToken);
        }
    }
}
