using MediatR;
using TDM.Application.Common.Interfaces;

namespace TDM.Application.Doc.TallyQuantityVariances.Commands.ConfirmTallyQuantityVariance
{
    public class ConfirmTallyQuantityVarianceCommandHandler
        : IRequestHandler<ConfirmTallyQuantityVarianceCommand, bool>
    {
        private readonly ITallyQuantityVarianceExternalService _externalService;

        public ConfirmTallyQuantityVarianceCommandHandler(ITallyQuantityVarianceExternalService externalService)
        {
            _externalService = externalService;
        }

        public Task<bool> Handle(ConfirmTallyQuantityVarianceCommand request, CancellationToken cancellationToken)
        {
            return _externalService.ConfirmTallyQuantityVariance(request.Id, request.TerminalCode, cancellationToken);
        }
    }
}
