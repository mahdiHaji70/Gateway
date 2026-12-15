using MediatR;

namespace TDM.Application.Doc.Declarations.Commands.CreateDeclarationWithDetails
{
    public record CreateDeclarationWithDetailsCommand : IRequest<Guid>
    {
        public string Number { get; init; } = default!;
        public DateTime Date { get; init; } = default!;
        public DateTime StartDate { get; init; } = default!;
        public DateTime EndDate { get; init; } = default!;
        public Guid ConsigneeId { get; set; }
        public Guid? ConsigneerepId { get; set; }
        public Guid TrafficId { get; set; }
        public string Description { get; set; } = default!;
        public string TerminalCode { get; set; } = default!;
        public List<CreateDeclarationItemCommand> DeclarationItems { get; set; } = new();
    }

    public class CreateDeclarationItemCommand
    {
        public long Quantity { get; set; }
        public decimal GrossWeight { get; set; }
        public decimal NetWeight { get; set; }
        public Guid CommodityId { get; set; }
        public Guid PackageId { get; set; }
        public Guid CargoTypeId { get; set; }
        public List<CreateDeclarationContainerCommand> DeclarationContainers { get; set; } = new();
    }

    public class CreateDeclarationContainerCommand
    {
        public Guid ContainerId { get; set; }
        public List<CreateDeclarationContainerGoodCommand> DeclarationContainerGoods { get; set; } = new();
    }

    public class CreateDeclarationContainerGoodCommand
    {
        public long Quantity { get; set; }
        public decimal Weight { get; set; }
        public string? Description { get; set; }
        public Guid CommodityId { get; set; }
        public Guid PackageId { get; set; }
    }
}
