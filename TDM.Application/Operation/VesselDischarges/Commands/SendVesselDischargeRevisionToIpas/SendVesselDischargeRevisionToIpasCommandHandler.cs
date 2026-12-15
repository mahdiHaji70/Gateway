using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TDM.Application.Common.Exceptions;
using TDM.Application.Common.Interfaces;
using TDM.Domain.Entities;

namespace TDM.Application.Operation.VesselDischarges.Commands.SendVesselDischargeRevisionToIpas
{
    public class SendVesselDischargeRevisionToIpasCommandHandler : IRequestHandler<SendVesselDischargeRevisionToIpasCommand, List<SendVesselDischargeRevisionToIpasResponse>>
    {
        private readonly IVesselDischargeRepository _vesselDischargeRepository;
        private readonly IVesselDischargeExternalService _vesselDischargeExternalService;
        private readonly IUnitOfWork _unitOfWork;

        public SendVesselDischargeRevisionToIpasCommandHandler(IUnitOfWork unitOfWork
            , IVesselDischargeRepository vesselDischargeRepository
            , IVesselDischargeExternalService vesselDischargeExternalService)
        {
            _vesselDischargeRepository = vesselDischargeRepository;
            _vesselDischargeExternalService = vesselDischargeExternalService;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<SendVesselDischargeRevisionToIpasResponse>> Handle(SendVesselDischargeRevisionToIpasCommand request, CancellationToken cancellationToken)
        {
            var vesselDischarges = await _vesselDischargeRepository.GetSentVesselDischargesToIpasAsync(request.ManifestItemId, cancellationToken);

            if (vesselDischarges == null || !vesselDischarges.Any())
                throw new NotFoundException("No previously sent vessel discharge records found for IPAS revision");

            var sendVesselDischargeToIpasRequests = SendVesselDischargeRevisionToIpasRequestMapper.Map(vesselDischarges);
            var response = await _vesselDischargeExternalService.SendVesselDischargeRevisionToIpas(sendVesselDischargeToIpasRequests, cancellationToken);

            vesselDischarges.Join(response.Where(x => x.IpasVesselDischargeRevisionId != Guid.Empty),
            vd => vd.Id,
            r => r.VesselDischargeId,
            (vd, r) => new { VesselDischarge = vd, Response = r })
             .ToList()
             .ForEach(pair => pair.VesselDischarge.SetIpasRevisionReceived(pair.Response.IpasVesselDischargeRevisionId));

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return response;
        }
    }
}
