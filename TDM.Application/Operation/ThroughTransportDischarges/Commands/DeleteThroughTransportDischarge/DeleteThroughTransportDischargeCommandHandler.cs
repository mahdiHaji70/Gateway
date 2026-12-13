using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Exceptions;

namespace TDM.Application.Operation.ThroughTransportDischarges.Commands.DeleteThroughTransportDischarge
{
    public class DeleteThroughTransportDischargeCommandHandler : IRequestHandler<DeleteThroughTransportDischargeCommand, bool>
    {
        private readonly IThroughTransportDischargeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        public DeleteThroughTransportDischargeCommandHandler(IThroughTransportDischargeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> Handle(DeleteThroughTransportDischargeCommand request, CancellationToken cancellationToken)
        {
            var discharge = await _repository.GetAsync(request.Id) ?? throw new NotFoundException("Through transport discharge");
            if (discharge.IpasThroughTransportDischargeId.HasValue)
                throw new Exception("A discharge already sent to IPAS cannot be deleted.");
            _repository.Delete(discharge);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
