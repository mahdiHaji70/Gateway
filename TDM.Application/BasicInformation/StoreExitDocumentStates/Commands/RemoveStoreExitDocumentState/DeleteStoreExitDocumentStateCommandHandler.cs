using FluentValidation;
using FluentValidation.Results;
using MediatR;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Enums;

namespace TDM.Application.BasicInformation.StoreExitDocumentStates.Commands.RemoveStoreExitDocumentState
{
    public class DeleteStoreExitDocumentStateCommandHandler
        : IRequestHandler<DeleteStoreExitDocumentStateCommand, bool>
    {
        private readonly IStoreExitDocumentStateRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteStoreExitDocumentStateCommandHandler(
            IStoreExitDocumentStateRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(
            DeleteStoreExitDocumentStateCommand request,
            CancellationToken cancellationToken)
        {
            var state = await _repository.GetAsync(request.Id);
            if (state is null)
                throw new NotFoundException("Store exit document state");

            if (Enum.GetNames<StoreExitDocumentStateCode>().Contains(state.Code, StringComparer.OrdinalIgnoreCase))
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.Id), "System store exit document states cannot be deleted.")
                });

            if (await _repository.IsInUseAsync(state.Id, cancellationToken))
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.Id), "A state assigned to store exit documents cannot be deleted.")
                });

            _repository.Delete(state);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
