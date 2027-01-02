using System.ComponentModel.DataAnnotations;

namespace ExternalIntegration.Service.Sync.DTOs
{
    public class ChangeOwnerRequestQueryDto : IValidatableObject
    {
        [Required]
        public string TerminalCode { get; set; } = null!;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FromDate == default)
                yield return new ValidationResult("From date is required.", [nameof(FromDate)]);
            if (ToDate == default)
                yield return new ValidationResult("To date is required.", [nameof(ToDate)]);
            if (FromDate > ToDate)
                yield return new ValidationResult("From date cannot be after to date.", [nameof(FromDate), nameof(ToDate)]);
        }
    }
}
