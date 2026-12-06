using MediatR;

namespace TDM.Application.Doc.TallyQuantityVariances.Commands.ConfirmTallyQuantityVariance
{
    public record ConfirmTallyQuantityVarianceCommand(Guid Id, string TerminalCode) : IRequest<bool>;
}
