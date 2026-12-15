using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;

namespace TDM.Application.BasicInformation.TransportTypes.Commands.UpdateTransportType
{
    public class UpdateTransportTypeCommandHandler : IRequestHandler<UpdateTransportTypeCommand, Guid>
    {

        private readonly IRepository<TransportType> _transportTypeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateTransportTypeCommandHandler(IUnitOfWork unitOfWork
            , IRepository<TransportType> transportTypeRepository)
        {
            _unitOfWork = unitOfWork;
            _transportTypeRepository = transportTypeRepository;
        }

        public async Task<Guid> Handle(UpdateTransportTypeCommand request, CancellationToken cancellationToken)
        {
            var transportType = await _transportTypeRepository.GetAsync(request.Id);

            if (transportType == null)
                throw new Exception("transport type not found");

            transportType.Update(request.Name);

            _transportTypeRepository.Update(transportType);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return transportType.Id;
        }
    }
}
