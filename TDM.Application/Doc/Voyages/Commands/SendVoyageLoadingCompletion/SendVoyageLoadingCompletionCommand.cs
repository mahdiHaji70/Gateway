using MediatR;

namespace TDM.Application.Doc.Voyages.Commands.SendVoyageLoadingCompletion
{
    public record SendVoyageLoadingCompletionCommand(Guid VoyageId, string TerminalCode) : IRequest<bool>;
}
