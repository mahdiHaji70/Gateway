using MediatR;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.RemoveStoreExitDocumentState
{
    public record DeleteStoreExitDocumentStateCommand(Guid Id) : IRequest<bool>;
}
