using MediatR;
using TDM.Application.Doc.StoreExitDocuments.DTOs;

namespace TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitDischargeParents
{
    public sealed record GetStoreExitDischargeParentsQuery(Guid StoreExitDocumentId)
        : IRequest<IReadOnlyList<StoreExitDischargeParentDto>>;
}
