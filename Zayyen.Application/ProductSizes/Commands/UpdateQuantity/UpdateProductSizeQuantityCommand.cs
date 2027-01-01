using Zayyen.Application.Dto.ProductSize.Response;

namespace Zayyen.Application.ProductSizes.Commands.UpdateQuantity;

public class UpdateProductSizeQuantityCommand : IRequest<Result<ResponseGetProductSizeDto>>
{
    public int ProductVariantId { get; set; }
    public int Quantity { get; set; }
}
