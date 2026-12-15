using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace TDM.Application.Operation.VesselDischarges.Commands.SendVesselDischargeRevisionToIpas
{
    public class SendVesselDischargeRevisionToIpasCommand : IRequest<List<SendVesselDischargeRevisionToIpasResponse>>
    {
        public Guid ManifestItemId { get; set; }

        public SendVesselDischargeRevisionToIpasCommand(Guid manifestItemId)
        {
            ManifestItemId = manifestItemId;
        }
    }
}
