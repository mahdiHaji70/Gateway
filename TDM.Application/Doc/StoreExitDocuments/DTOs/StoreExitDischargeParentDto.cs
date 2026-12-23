namespace TDM.Application.Doc.StoreExitDocuments.DTOs
{
    public sealed class StoreExitDischargeParentDto
    {
        public Guid Id { get; init; }
        public string? StoreName { get; init; }
        public string? ContainerNo { get; init; }
        public string? CommodityName { get; init; }
        public DateTime Date { get; init; }
        public long RemainingPackNb { get; init; }
        public decimal RemainingWeight { get; init; }
        public decimal UnitWeight { get; init; }
    }
}
