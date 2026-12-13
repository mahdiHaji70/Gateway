using System;
using System.Collections.Generic;
using System.Text;

namespace TDM.Infrastructure.Integrations.Requests
{
    public class ContainerThroughTransportDischargeToIpasDto
    {
        public string ContainerNo { get; set; } = null!;
        public string ContainerTypeAndSizeCode { get; set; } = null!;
        public string SealNumber { get; set; } = null!;
        public string? Remark { get; set; }
        public bool IsDangerous { get; set; }
        public bool DangerousNotNoticed { get; set; }

        public DangerousSpecificationThroughTransportDischargeToIpasDto DangerousSpecification { get; set; } = new();
        public DischargeSpecificationThroughTransportDischargeToIpasDto DischargeSpecification { get; set; } = new();
    }
}
