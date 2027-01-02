using System.ComponentModel.DataAnnotations;

namespace ExternalIntegration.Service.Sync.DTOs
{
    public class WarehouseReceiptRequestConfirmationDto : IValidatableObject
    {
        [Required]
        public string TerminalCode { get; set; } = null!;
        public Guid RequestId { get; set; }
        [Required]
        public bool? IsApproved { get; set; }
        public string? Description { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (RequestId == Guid.Empty)
                yield return new ValidationResult("Request id is required.", [nameof(RequestId)]);
        }
    }
}
