using Zayyen.Core.Entity;

namespace Zayyen.Application.ProductImages.Commands.Delete;

public class DeleteProductImageCommand : IRequest<Result>
{
    public int ImageId { get; set; }
}
