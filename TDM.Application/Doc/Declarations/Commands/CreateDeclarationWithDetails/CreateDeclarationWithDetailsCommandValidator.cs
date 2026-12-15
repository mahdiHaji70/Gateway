using FluentValidation;

namespace TDM.Application.Doc.Declarations.Commands.CreateDeclarationWithDetails
{
    public class CreateDeclarationWithDetailsCommandValidator : AbstractValidator<CreateDeclarationWithDetailsCommand>
    {
        public CreateDeclarationWithDetailsCommandValidator()
        {
            RuleFor(x => x.Number)
            .NotEmpty()
            .MaximumLength(50);

            RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("Start date is required.");

            RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("Start date is required.");

            RuleFor(x => x.EndDate)
            .NotEmpty()
            .WithMessage("End date is required.");

            RuleFor(x => x.ConsigneeId)
                .NotEmpty()
                .WithMessage("Consignee Id is required.");
            
            RuleFor(x => x.ConsigneerepId)
                .Must(id => !id.HasValue || id.Value != Guid.Empty)
                .WithMessage("Consignee rep Id cannot be empty.");

            RuleFor(x => x.TrafficId)
                .NotEmpty()
                .WithMessage("Traffic Id is required.");

            RuleFor(x => x.TerminalCode)
                .NotEmpty()
                .WithMessage("Terminal code is required.");

            RuleFor(x => x.DeclarationItems).NotNull().NotEmpty();

            RuleForEach(x => x.DeclarationItems)
                .SetValidator(new CreateDeclarationItemCommandValidator())
                .When(x => x.DeclarationItems != null);
        }
    }

    public class CreateDeclarationItemCommandValidator : AbstractValidator<CreateDeclarationItemCommand>
    {
        public CreateDeclarationItemCommandValidator()
        {
            RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0);
            RuleFor(x => x.GrossWeight).GreaterThan(0);
            RuleFor(x => x.NetWeight)
                .GreaterThanOrEqualTo(0)
                .LessThanOrEqualTo(x => x.GrossWeight);
            RuleFor(x => x.CommodityId).NotEmpty();
            RuleFor(x => x.PackageId).NotEmpty();
            RuleFor(x => x.CargoTypeId).NotEmpty();

            RuleForEach(x => x.DeclarationContainers)
                .SetValidator(new CreateDeclarationContainerCommandValidator())
                .When(x => x.DeclarationContainers != null);
        }
    }

    public class CreateDeclarationContainerCommandValidator : AbstractValidator<CreateDeclarationContainerCommand>
    {
        public CreateDeclarationContainerCommandValidator()
        {
            RuleFor(x => x.ContainerId).NotEmpty();

            RuleForEach(x => x.DeclarationContainerGoods)
                .SetValidator(new CreateDeclarationContainerGoodCommandValidator())
                .When(x => x.DeclarationContainerGoods != null);
        }
    }

    public class CreateDeclarationContainerGoodCommandValidator : AbstractValidator<CreateDeclarationContainerGoodCommand>
    {
        public CreateDeclarationContainerGoodCommandValidator()
        {
            RuleFor(x => x.Quantity).GreaterThan(0);
            RuleFor(x => x.Weight).GreaterThan(0);
            RuleFor(x => x.CommodityId).NotEmpty();
            RuleFor(x => x.PackageId).NotEmpty();
        }
    }
}
