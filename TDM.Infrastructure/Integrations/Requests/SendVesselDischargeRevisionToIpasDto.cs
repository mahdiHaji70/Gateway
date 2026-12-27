using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace TDM.Infrastructure.Integrations.Requests
{
    public class SendVesselDischargeRevisionToIpasDto
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public string VoyageNoticeNo { get; set; } = null!;
        public string TerminalCode { get; set; } = null!;
        public Guid BillOfLadingId { get; set; }
        public string TallyMan { get; set; } = null!;
        public string CarrierIdNumber { get; set; } = null!;
        public int CarrierType { get; set; }
        public decimal CarrierEmptyWeight { get; set; }
        public decimal CarrierFullWeight { get; set; }
        public DateTime GateInDateTime { get; set; }
        public DateTime GateOutDateTime { get; set; }
      
        public bool IsDischargeCompleted { get; set; }
        public string? Remark { get; set; }

        public List<SendGeneralCargoVesselDischargeRevisionToIpasDto> GeneralCargoList { get; set; } = [];
        public List<SendBulkVesselDischargeRevisionToIpasDto> BulkList { get; set; } = [];
        public List<SendContainerVesselDischargeRevisionToIpasDto> ContainerList { get; set; } = [];
    }
}
