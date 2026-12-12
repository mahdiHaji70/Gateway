using MediatR;

namespace TDM.Application.Doc.StoreExitDocuments.Commands.CancelStoreExitDocument
{
    public record CancelStoreExitDocumentCommand(Guid StoreExitDocumentId) : IRequest;
}
