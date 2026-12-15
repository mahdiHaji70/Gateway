using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;

namespace TDM.Application.Operation.TerminalDischarges.Commands.CreateTerminalDischarge
{

    public class CreateTerminalDischargeCommandHandler : IRequestHandler<CreateTerminalDischargeCommand, Guid>
    {
        private readonly IRepository<TerminalDischarge> _TerminalDischargeRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<DeclarationItem> _declarationItemRepository;

        public CreateTerminalDischargeCommandHandler(IUnitOfWork unitOfWork
            , IRepository<TerminalDischarge> TerminalDischargeRepository
            , IRepository<DeclarationItem> declarationItemRepository)
        {
            _unitOfWork = unitOfWork;
            _unitOfWork = unitOfWork;
            _TerminalDischargeRepository = TerminalDischargeRepository;
            _declarationItemRepository = declarationItemRepository;
        }

        public async Task<Guid> Handle(CreateTerminalDischargeCommand request, CancellationToken cancellationToken)
        {
            var declarationItem = await _declarationItemRepository.GetAsync(request.DeclarationItemId)
                ?? throw new Exception("Declaration item not found");

            var terminalDischarge = new TerminalDischarge(
                                          request.TerminalCode,
                                          request.StoreId,
                                          request.DeclarationItemId,
                                          request.WayBillNo,
                                          request.WayBillId,
                                          request.DischargeDate,
                                          request.VehicleNumber,
                                          request.PackNB,
                                          request.Weight,
                                          request.Volume,
                                          declarationItem.CargoTypeId,
                                          request.IsNonPalletized,
                                          request.IsDamaged,
                                          request.IsVoluminous,
                                          request.IsDangerous,
                                          request.DangerousCode,
                                          request.Classification,
                                          request.IgnitionTemperature,
                                          request.IgnitionTemperatureUnit,
                                          width: request.Width,
                                          height: request.Height,
                                          length: request.Length,
                                       transportTypeId: request.TransportTypeId,
                                       isDischargeCompleted: request.IsDischargeCompleted
                                      );

            await _TerminalDischargeRepository.InsertAsync(terminalDischarge);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return terminalDischarge.Id;
        }

    }
}
