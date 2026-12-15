using System.ComponentModel.DataAnnotations;

namespace ExternalIntegration.Service.Sync.DTOs
{
    public class VoyageDischargingCompletionDto
    {
        [Required]
        public string TerminalCode { get; set; } = null!;
        [Required]
        public string NoticeNo { get; set; } = null!;
    }
}
