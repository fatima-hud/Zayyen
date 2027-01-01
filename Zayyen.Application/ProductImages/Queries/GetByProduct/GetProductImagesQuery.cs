using Zayyen.Application.Dto.Product.Response;
using Zayyen.Core.Entity;

namespace Zayyen.Application.ProductImages.Queries.GetByProduct;

public class GetProductImagesQuery : IRequest<Result<List<ResponseProductImageDto>>>
{
    public int ProductId { get; set; }
}
