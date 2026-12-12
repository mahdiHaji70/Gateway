using FluentValidation;

namespace TDM.Application.Doc.StoreExitDocuments.Queries.GetStoreExitReceiptLookup
{
    public class GetStoreExitReceiptLookupQueryValidator : AbstractValidator<GetStoreExitReceiptLookupQuery>
    {
        public GetStoreExitReceiptLookupQueryValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.Search).MaximumLength(100);
        }
    }
}
