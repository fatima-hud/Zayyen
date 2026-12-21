using MediatR;
using Zayyen.Application.Dto.Product.Request;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Products.Commands.Create
{
    public sealed record CreateProductCommand : IRequest<Result<ResponseProductDetailsDto>>
    {

        public string UserId { get; set; } = null!;
        public RequestAddProductDto Request { get; set; } = null!;

    }
}
