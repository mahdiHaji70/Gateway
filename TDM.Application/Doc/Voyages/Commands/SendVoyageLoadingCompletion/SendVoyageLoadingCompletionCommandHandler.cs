using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;

namespace TDM.Application.Doc.Voyages.Commands.SendVoyageLoadingCompletion
{
    public class SendVoyageLoadingCompletionCommandHandler : IRequestHandler<SendVoyageLoadingCompletionCommand, bool>
    {
        private readonly IVoyageRepository _repository;
        private readonly IVoyageExternalService _externalService;

        public SendVoyageLoadingCompletionCommandHandler(IVoyageRepository repository, IVoyageExternalService externalService)
        {
            _repository = repository;
            _externalService = externalService;
        }

        public async Task<bool> Handle(SendVoyageLoadingCompletionCommand request, CancellationToken cancellationToken)
        {
            var voyage = await _repository.GetAsync(request.VoyageId)
                ?? throw new NotFoundException("Voyage");

            if (string.IsNullOrWhiteSpace(voyage.NoticeNo))
                throw new Exception("Voyage notice number is required.");

            var completionRequest = SendVoyageLoadingCompletionRequestMapper.Map(voyage, request.TerminalCode);
            return await _externalService.SendVoyageLoadingCompletion(completionRequest, cancellationToken);
        }
    }
}
