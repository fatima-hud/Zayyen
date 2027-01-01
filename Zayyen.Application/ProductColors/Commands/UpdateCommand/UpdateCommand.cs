using Microsoft.AspNetCore.Http;
using Zayyen.Application.Dto.Response;

namespace Zayyen.Application.ProductColors.Commands.UpdateCommand;

public sealed record UpdateCommand : IRequest<Result<ResponseClothingItemDto>>
{
    public int clothItemId { get; set; }
    public string? Color { get; set; }

    public IFormFile? Image { get; set; }
}
