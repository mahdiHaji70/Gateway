using FluentValidation;
using TDM.Domain.Enums;

namespace TDM.Application.Doc.ThroughTransports.Commands.CreateThroughTransport
{
    public class CreateThroughTransportCommandValidator : AbstractValidator<CreateThroughTransportCommand>
    {
        public CreateThroughTransportCommandValidator()
        {
            RuleFor(x => x.ManifestItemId).NotEqual(Guid.Empty).When(x => x.ManifestItemId.HasValue);
            RuleFor(x => x.DeclarationId).NotEqual(Guid.Empty).When(x => x.DeclarationId.HasValue);
            RuleFor(x => x).Must(x => !x.ManifestItemId.HasValue || !x.DeclarationId.HasValue)
                .WithMessage("A through transport cannot reference both a manifest item and a declaration.");
            RuleFor(x => x.IpasThroughTransportId).NotEmpty();
            RuleFor(x => x.TerminalCode).NotEmpty();
            RuleFor(x => x.No).NotEmpty();
            RuleFor(x => x.CargoTypeId)
                .Must(x => x == CargoTypes.GeneralCargo || x == CargoTypes.Bulk || x == CargoTypes.Container)
                .WithMessage("Invalid cargo type.");
            RuleFor(x => x.ThroughTransportGoods).Empty().When(x => x.CargoTypeId == CargoTypes.Container);
            RuleFor(x => x.ThroughTransportContainers).Empty().When(x => x.CargoTypeId != CargoTypes.Container);
            RuleFor(x => x.CargoOwnerNationalId).NotEmpty().MaximumLength(20);
            RuleFor(x => x.CargoOwnerRepNationalId).MaximumLength(20);
            RuleFor(x => x.ArrivalTypeCode).NotEmpty().MaximumLength(50);
            RuleFor(x => x.IssueDate).NotEmpty();
            RuleFor(x => x.FromDate).NotEmpty();
            RuleFor(x => x.ToDate).NotEmpty().GreaterThanOrEqualTo(x => x.FromDate);
            RuleFor(x => x.ThroughTransportGoods).NotNull();
            RuleFor(x => x.ThroughTransportContainers).NotNull();
            RuleFor(x => x).Must(x => (x.ThroughTransportGoods?.Count ?? 0) + (x.ThroughTransportContainers?.Count ?? 0) > 0)
                .WithMessage("At least one good or container is required.");
            RuleFor(x => x.TerminalCode).MaximumLength(100);
            RuleFor(x => x.No).MaximumLength(100);
            RuleFor(x => x.Port).MaximumLength(100);
            RuleFor(x => x.CustomsProcedureCode).MaximumLength(100);
            RuleFor(x => x.CustomsProcedure).MaximumLength(100);
            RuleFor(x => x.CountryOriginCode).MaximumLength(10);
            RuleFor(x => x.CityOriginCode).MaximumLength(10);
            RuleFor(x => x.CountryDestinationCode).MaximumLength(10);
            RuleFor(x => x.VoyageNoticeNo).MaximumLength(50);
            RuleFor(x => x.ArrivalVoyageNo).MaximumLength(50);
            When(x => x.ArrivalTypeCode?.Trim() == ((int)ArrivalTypeCode.MarineSide).ToString() || x.ManifestItemId.HasValue, () =>
            {
                RuleFor(x => x.VoyageNoticeNo).NotEmpty();
                RuleFor(x => x.ArrivalVoyageNo).NotEmpty();
            });
            RuleFor(x => x.VoyageShippingAgentNationalId).MaximumLength(20);
            RuleFor(x => x.VoyageShippingAgentNationalId).NotEmpty()
                .When(x => x.ArrivalTypeCode?.Trim() == ((int)ArrivalTypeCode.MarineSide).ToString() || x.ManifestItemId.HasValue);
            RuleForEach(x => x.ThroughTransportGoods).NotNull().SetValidator(new CreateThroughTransportGoodCommandValidator());
            RuleForEach(x => x.ThroughTransportContainers).NotNull().SetValidator(new CreateThroughTransportContainerCommandValidator());
        }
    }

    public class CreateThroughTransportGoodCommandValidator : AbstractValidator<CreateThroughTransportGoodCommand>
    {
        public CreateThroughTransportGoodCommandValidator()
        {
            RuleFor(x => x.HSCode).MaximumLength(100);
            RuleFor(x => x.HSCode).NotEmpty();
            RuleFor(x => x.PackageCode).MaximumLength(100);
            RuleFor(x => x.PackageCode).NotEmpty().When(x => x.PackageQuantity > 0);
            RuleFor(x => x.Description).MaximumLength(2000);
            RuleFor(x => x.GrossWeight).GreaterThanOrEqualTo(0);
            RuleFor(x => x.NetWeight).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PackageQuantity).GreaterThanOrEqualTo(0);
            RuleFor(x => x.NetWeight).LessThanOrEqualTo(x => x.GrossWeight);
            RuleFor(x => x.Volume).GreaterThanOrEqualTo(0);
        }
    }

    public class CreateThroughTransportContainerCommandValidator : AbstractValidator<CreateThroughTransportContainerCommand>
    {
        public CreateThroughTransportContainerCommandValidator()
        {
            RuleFor(x => x.ContainerNo).MaximumLength(100);
            RuleFor(x => x.ContainerNo).NotEmpty();
            RuleFor(x => x.ContainerTypeAndSizeCode).MaximumLength(100);
            RuleFor(x => x.ContainerTypeAndSizeCode).NotEmpty();
            RuleFor(x => x.ThroughTransportContainerGoods).NotNull().NotEmpty();
            RuleForEach(x => x.ThroughTransportContainerGoods).NotNull().SetValidator(new CreateThroughTransportContainerGoodCommandValidator());
        }
    }

    public class CreateThroughTransportContainerGoodCommandValidator : AbstractValidator<CreateThroughTransportContainerGoodCommand>
    {
        public CreateThroughTransportContainerGoodCommandValidator()
        {
            RuleFor(x => x.HSCode).MaximumLength(100);
            RuleFor(x => x.HSCode).NotEmpty();
            RuleFor(x => x.PackageCode).MaximumLength(100);
            RuleFor(x => x.PackageCode).NotEmpty().When(x => x.PackageQuantity > 0);
            RuleFor(x => x.Description).MaximumLength(2000);
            RuleFor(x => x.Weight).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PackageQuantity).GreaterThanOrEqualTo(0);
        }
    }
}
