using Microsoft.AspNetCore.Http;
using Zayyen.Application.Services.Images;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Core.Entity;

namespace Zayyen.Application.ProductImages.Commands.Add;

public class AddProductImageCommand : IRequest<Result<ResponseProductImageDto>>
{
    public int ProductId { get; set; }
    public string Color { get; set; } = string.Empty;
    public IFormFile Image { get; set; } = null!;
}
