using MediatR;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.CreateStoreExitDocumentState
{
    public record CreateStoreExitDocumentStateCommand : IRequest<Guid>
    {
        public string Name { get; init; } = string.Empty;
        public string Code { get; init; } = string.Empty;
    }
}
