using FluentValidation;
using FluentValidation.Results;
using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.CreateStoreExitDocumentState
{
    public class CreateStoreExitDocumentStateCommandHandler
        : IRequestHandler<CreateStoreExitDocumentStateCommand, Guid>
    {
        private readonly IStoreExitDocumentStateRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateStoreExitDocumentStateCommandHandler(
            IStoreExitDocumentStateRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(
            CreateStoreExitDocumentStateCommand request,
            CancellationToken cancellationToken)
        {
            if (await _repository.CodeExistsAsync(request.Code, cancellationToken: cancellationToken))
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.Code), "A store exit document state with this code already exists.")
                });

            if (Enum.GetNames<StoreExitDocumentStateCode>().Contains(request.Code, StringComparer.OrdinalIgnoreCase))
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.Code), "This code is reserved for a system state and cannot be recreated.")
                });

            var state = new StoreExitDocumentState(request.Name, request.Code);
            await _repository.InsertAsync(state);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return state.Id;
        }
    }
}
