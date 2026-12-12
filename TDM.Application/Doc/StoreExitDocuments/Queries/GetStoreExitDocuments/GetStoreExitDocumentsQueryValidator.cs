using FluentValidation;

namespace TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitDocuments
{
    public class GetStoreExitDocumentsQueryValidator : AbstractValidator<GetStoreExitDocumentsQuery>
    {
        public GetStoreExitDocumentsQueryValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.Search).MaximumLength(100);
            RuleFor(x => x.DateTo)
                .Must((query, dateTo) => !query.DateFrom.HasValue
                    || !dateTo.HasValue
                    || dateTo.Value.Date >= query.DateFrom.Value.Date)
                .WithMessage("Date to must be greater than or equal to date from.");
        }
    }
}
