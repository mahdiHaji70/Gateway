using MediatR;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.UpdateStoreExitDocumentState
{
    public record UpdateStoreExitDocumentStateCommand : IRequest<Guid>
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Code { get; init; } = string.Empty;
    }
}
