using Zayyen.Application.Dto.Product.Response;

public class GetProductQuery : IRequest<Result<ResponseProductDetailsDto>>
{
    public int ProductId { get; set; }

}