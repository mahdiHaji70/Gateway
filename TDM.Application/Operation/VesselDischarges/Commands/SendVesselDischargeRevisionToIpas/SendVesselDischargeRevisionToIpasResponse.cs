using System;
using System.Collections.Generic;
using System.Text;

namespace TDM.Application.Operation.VesselDischarges.Commands.SendVesselDischargeRevisionToIpas
{
    public class SendVesselDischargeRevisionToIpasResponse
    {
        public Guid VesselDischargeId { get; set; }
        public Guid IpasVesselDischargeRevisionId { get; set; }
        public string ErrorMessage { get; set; } = null!;
    }
}
