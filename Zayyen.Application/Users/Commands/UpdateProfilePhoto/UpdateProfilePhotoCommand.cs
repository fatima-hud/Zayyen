using Microsoft.AspNetCore.Http;
using Zayyen.Application.Services.Images;

namespace Zayyen.Application.Users.Commands.UpdateProfilePhoto;

public class UpdateProfilePhotoCommand : IRequest<Result<string>>
{
    public IFormFile Image { get; set; } = null!;
}
