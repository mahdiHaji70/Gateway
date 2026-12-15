using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;

namespace TDM.Application.BasicInformation.TransportTypes.Commands.CreateTransportType
{

    public class CreateTransportTypeCommandHandler : IRequestHandler<CreateTransportTypeCommand, Guid>
    {
        private readonly IRepository<TransportType> _transportTypeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateTransportTypeCommandHandler(IUnitOfWork unitOfWork
            , IRepository<TransportType> transportTypeRepository)
        {
            _unitOfWork = unitOfWork;
            _transportTypeRepository = transportTypeRepository;
        }

        public async Task<Guid> Handle(CreateTransportTypeCommand request, CancellationToken cancellationToken)
        {
            var transportType = new TransportType(request.Name);

            await _transportTypeRepository.InsertAsync(transportType);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return transportType.Id;
        }

    }
}
