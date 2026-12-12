using MediatR;
using TDM.Application.Doc.StoreExitDocuments.DTOs;

namespace TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitDocumentById
{
    public record GetStoreExitDocumentByIdQuery(Guid Id) : IRequest<StoreExitDocumentDto>;
}
