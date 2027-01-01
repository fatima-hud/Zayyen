using FluentValidation;

namespace Zayyen.Application.Stores.Commands.SoftDeleteStore
{
    public class SoftDeleteStoreCommandValidator : AbstractValidator<SoftDeleteStoreCommand>
    {
        public SoftDeleteStoreCommandValidator()
        {
         
            RuleFor(x => x.StoreId).GreaterThan(0);
        }
    }
}
