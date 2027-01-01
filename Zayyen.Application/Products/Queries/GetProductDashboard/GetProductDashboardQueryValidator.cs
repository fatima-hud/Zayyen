using FluentValidation;

namespace Zayyen.Application.Products.Queries.GetProductDashboard
{
    public class GetProductDashboardQueryValidator : AbstractValidator<GetProductDashboardQuery>
    {
        public GetProductDashboardQueryValidator()
        {
           
            RuleFor(x => x.StoreId)
                .GreaterThan(0)
                .WithMessage("معرّف المتجر غير صالح");

            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1)
                .WithMessage("رقم الصفحة يجب أن يكون أكبر من صفر");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50)
                .WithMessage("حجم الصفحة يجب أن يكون بين 1 و50");
        }
    }
}