using System.ComponentModel.DataAnnotations;

namespace TDM.Application.Doc.StoreReceipts.DTOs
{
    public class StoreReceiptDimensionsRevisionDestinationDto : IValidatableObject
    {
        public decimal PackageQuantity { get; set; }
        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal NetWeight { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!Length.HasValue && !Width.HasValue && !Height.HasValue)
                yield return new ValidationResult(
                    "At least one of length, width or height is required.",
                    new[] { nameof(Length), nameof(Width), nameof(Height) });
        }
    }
}
