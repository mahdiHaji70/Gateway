using MediatR;
using TDM.Application.BasicInformation.StoreExitDocumentStates.DTOs;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Queries.GetStoreExitDocumentStateById
{
    public record GetStoreExitDocumentStateByIdQuery(Guid Id) : IRequest<StoreExitDocumentStateDto>;
}
