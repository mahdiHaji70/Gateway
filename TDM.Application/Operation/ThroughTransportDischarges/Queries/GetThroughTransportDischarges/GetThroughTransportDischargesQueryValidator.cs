using FluentValidation;

namespace TDM.Application.Operation.ThroughTransportDischarges.Queries.GetThroughTransportDischarges
{
    public class GetThroughTransportDischargesQueryValidator : AbstractValidator<GetThroughTransportDischargesQuery>
    {
        public GetThroughTransportDischargesQueryValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThan(0);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 200);
            RuleFor(x => x.DateTo).GreaterThanOrEqualTo(x => x.DateFrom)
                .When(x => x.DateFrom.HasValue && x.DateTo.HasValue);
        }
    }
}
