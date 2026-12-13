using MediatR;
using TDM.Application.Common.Interfaces;
using TDM.Application.Common.Exceptions;
using TDM.Domain.Entities;
using TDM.Domain.Enums;

namespace TDM.Application.Operation.ThroughTransportDischarges.Commands.CreateThroughTransportDischarge
{
    public class CreateThroughTransportDischargeCommandHandler : IRequestHandler<CreateThroughTransportDischargeCommand, Guid>
    {
        private readonly IThroughTransportDischargeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IThroughTransportRepository _throughTransportRepository;
        private readonly IRepository<ThroughTransportGood> _goodRepository;
        private readonly IRepository<ThroughTransportContainer> _containerRepository;

        public CreateThroughTransportDischargeCommandHandler(
            IThroughTransportDischargeRepository repository,
            IUnitOfWork unitOfWork,
            IThroughTransportRepository throughTransportRepository,
            IRepository<ThroughTransportGood> goodRepository,
            IRepository<ThroughTransportContainer> containerRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _throughTransportRepository = throughTransportRepository;
            _goodRepository = goodRepository;
            _containerRepository = containerRepository;
        }

        public async Task<Guid> Handle(CreateThroughTransportDischargeCommand request, CancellationToken cancellationToken)
        {
            var transport = await _throughTransportRepository.GetAsync(request.ThroughTransportId)
                ?? throw new NotFoundException("Through transport");
            if (!string.Equals(transport.TerminalCode, request.TerminalCode.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new Exception("The discharge terminal must match the through transport terminal.");
            if (transport.CargoTypeId == CargoTypes.Container)
            {
                if (!request.ThroughTransportContainerId.HasValue || request.ThroughTransportGoodId.HasValue)
                    throw new Exception("Container cargo must reference a through transport container.");
            }
            else if (!request.ThroughTransportGoodId.HasValue || request.ThroughTransportContainerId.HasValue)
                throw new Exception("General and bulk cargo must reference a through transport good.");

            if (request.ThroughTransportGoodId.HasValue)
            {
                var good = await _goodRepository.GetAsync(request.ThroughTransportGoodId.Value);
                if (good == null || good.ThroughTransportId != request.ThroughTransportId)
                    throw new Exception("The good must belong to the selected through transport.");
            }
            if (request.ThroughTransportContainerId.HasValue)
            {
                var container = await _containerRepository.GetAsync(request.ThroughTransportContainerId.Value);
                if (container == null || container.ThroughTransportId != request.ThroughTransportId)
                    throw new Exception("The container must belong to the selected through transport.");
                if (await _repository.ExistsByThroughTransportContainerIdAsync(request.ThroughTransportContainerId.Value, null, cancellationToken))
                    throw new Exception("The through transport container has already been discharged.");
            }

            var discharge = new ThroughTransportDischarge(
                   terminalCode: request.TerminalCode,
                   throughTransportId: request.ThroughTransportId,
                   throughTransportGoodId: request.ThroughTransportGoodId,
                   throughTransportContainerId: request.ThroughTransportContainerId,
                   dischargeDate: request.DischargeDate,
                   packNB: request.PackNB,
                   weight: request.Weight,
                   volume: request.Volume,
                   isNonPalletized: request.IsNonPalletized,
                   isDamaged: request.IsDamaged,
                   isVoluminous: request.IsVoluminous,
                   isDangerous: request.IsDangerous,
                   dangerousCode: request.DangerousCode,
                   classification: request.Classification,
                   ignitionTemperature: request.IgnitionTemperature,
                   ignitionTemperatureUnit: request.IgnitionTemperatureUnit,
                   unitWeight: request.UnitWeight,
                   width: request.Width,
                   height: request.Height,
                   length: request.Length,
                   storeId: request.StoreId);
            await _repository.InsertAsync(discharge);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return discharge.Id;
        }
    }
}
