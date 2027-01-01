using Microsoft.AspNetCore.Http;
using Zayyen.Application.Services.Images;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Users.Commands.UpdateProfilePhoto;

public class UpdateProfilePhotoCommandHandler : IRequestHandler<UpdateProfilePhotoCommand, Result<string>>
{
    private readonly UserManager<User> _userManager;
    private readonly IImageService _imageService;
    private readonly ICurrentUserService _currentUserService;

    public UpdateProfilePhotoCommandHandler(
        UserManager<User> userManager,
        IImageService imageService,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _imageService = imageService;
        _currentUserService = currentUserService;
    }

    public async Task<Result<string>> Handle(UpdateProfilePhotoCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<string>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<string>.NotFound("المستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<string>.BadRequest("المستخدم محظور");
        }
        if (request.Image == null)
            return Result<string>.BadRequest("لم يتم تحميل الملف");
        var image = await _imageService.UploadImageAsync(request.Image, cancellationToken);
        if (!image.IsSuccess)
        {
            return image;
        }
        await _imageService.DeleteImageAsync(user.ProfilePhoto);
        user.ProfilePhoto = image.Value;
        await _userManager.UpdateAsync(user);
        return Result<string>.Success(image.Value);

    }
}
