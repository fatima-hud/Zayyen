using Zayyen.Core.Entity;

namespace Zayyen.Application.ProductImages.Commands.SetMain;

public class SetMainProductImageCommand : IRequest<Result>
{
    public int ImageId { get; set; }
}
