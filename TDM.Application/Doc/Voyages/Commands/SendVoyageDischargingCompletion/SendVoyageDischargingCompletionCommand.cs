using MediatR;

namespace TDM.Application.Doc.Voyages.Commands.SendVoyageDischargingCompletion
{
    public record SendVoyageDischargingCompletionCommand(Guid VoyageId, string TerminalCode) : IRequest<bool>;
}
