using FluentValidation;

public class SearchAdvancedQueryValidator : AbstractValidator<SearchAdvancedQuery>
{
    public SearchAdvancedQueryValidator()
    {
        

        
            RuleFor(x => x.MinPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinPrice.HasValue);

            RuleFor(x => x.MaxPrice)
                .GreaterThan(0)
                .When(x => x.MaxPrice.HasValue);

                RuleFor(x => x).
                Must(x => !x.MinPrice.HasValue || !x.MaxPrice.HasValue || x.MinPrice <= x.MaxPrice)         
                .WithMessage("الحد الأدنى للسعر يجب ألا يتجاوز الحد الأعلى");
       
    }
}