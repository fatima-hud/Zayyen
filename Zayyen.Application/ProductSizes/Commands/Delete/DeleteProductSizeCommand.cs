namespace Zayyen.Application.ProductSizes.Commands.Delete;

public class DeleteProductSizeCommand : IRequest<Result>
{
    public int ProductVariantId { get; set; }
}
