using Zayyen.Application.Dto.ProductSize.Response;

namespace Zayyen.Application.ProductSizes.Commands.Add;

public class AddProductSizesCommand : IRequest<Result<List<ResponseGetProductSizeDto>>>
{
    public int ProductImageId { get; set; }
    public List<RequestProductSizeDto> Sizes { get; set; } = new();
}
public class RequestProductSizeDto
{
    public enSize Size { get; set; }
    public int Quantity { get; set; }
}