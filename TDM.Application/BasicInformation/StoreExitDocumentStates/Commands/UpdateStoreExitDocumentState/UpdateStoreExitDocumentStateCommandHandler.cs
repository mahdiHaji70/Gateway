using FluentValidation;
using FluentValidation.Results;
using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.UpdateStoreExitDocumentState
{
    public class UpdateStoreExitDocumentStateCommandHandler
        : IRequestHandler<UpdateStoreExitDocumentStateCommand, Guid>
    {
        private readonly IStoreExitDocumentStateRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateStoreExitDocumentStateCommandHandler(
            IStoreExitDocumentStateRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(
            UpdateStoreExitDocumentStateCommand request,
            CancellationToken cancellationToken)
        {
            var state = await _repository.GetAsync(request.Id);
            if (state is null)
                throw new NotFoundException("Store exit document state");

            var isSystemState = Enum.GetNames<StoreExitDocumentStateCode>()
                .Contains(state.Code, StringComparer.OrdinalIgnoreCase);
            if (isSystemState && !string.Equals(state.Code, request.Code, StringComparison.Ordinal))
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.Code), "The code of a system state cannot be changed.")
                });

            if (!isSystemState && Enum.GetNames<StoreExitDocumentStateCode>()
                    .Contains(request.Code, StringComparer.OrdinalIgnoreCase))
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.Code), "This code is reserved for a system state.")
                });

            if (await _repository.CodeExistsAsync(request.Code, request.Id, cancellationToken))
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.Code), "A store exit document state with this code already exists.")
                });

            state.Update(request.Name, request.Code);
            _repository.Update(state);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return state.Id;
        }
    }
}
