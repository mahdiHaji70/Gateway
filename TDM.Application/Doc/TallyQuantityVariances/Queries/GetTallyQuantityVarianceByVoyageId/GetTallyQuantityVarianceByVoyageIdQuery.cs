using MediatR;
using TDM.Application.Doc.TallyQuantityVariances.DTOs;

namespace TDM.Application.Doc.TallyQuantityVariances.Queries.GetTallyQuantityVarianceByVoyageId
{
    public record GetTallyQuantityVarianceByVoyageIdQuery(Guid VoyageId)
        : IRequest<IEnumerable<TallyQuantityVarianceDto>>;
}
