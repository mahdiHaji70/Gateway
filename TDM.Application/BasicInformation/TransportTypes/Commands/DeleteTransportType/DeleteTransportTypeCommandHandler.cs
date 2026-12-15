using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;

namespace TDM.Application.BasicInformation.TransportTypes.Commands.DeleteTransportType
{
    public class DeleteTransportTypeCommandHandler : IRequestHandler<DeleteTransportTypeCommand, bool>
    {
        private readonly IRepository<TransportType> _transportTypeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTransportTypeCommandHandler(IUnitOfWork unitOfWork
            , IRepository<TransportType> transportTypeRepository)
        {
            _unitOfWork = unitOfWork;
            _transportTypeRepository = transportTypeRepository;
        }

        public async Task<bool> Handle(DeleteTransportTypeCommand request, CancellationToken cancellationToken)
        {
            var transportType = await _transportTypeRepository.GetAsync(request.Id);

            if (transportType == null)
                throw new Exception("transport type not found");

            _transportTypeRepository.Delete(transportType);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
