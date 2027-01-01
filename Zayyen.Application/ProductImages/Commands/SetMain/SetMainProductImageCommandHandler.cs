using Zayyen.Core.Entity;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.ProductImages.Commands.SetMain;

public class SetMainProductImageCommandHandler : IRequestHandler<SetMainProductImageCommand, Result>
{
    private readonly IProductImageRepository _imageRepository;
    private readonly IProductRepository _productRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public SetMainProductImageCommandHandler(
        IProductImageRepository imageRepository,
        IProductRepository productRepository,
        IStoreRepository storeRepository,
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _imageRepository = imageRepository;
        _productRepository = productRepository;
        _storeRepository = storeRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(SetMainProductImageCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result.UnAuthorized("المستخدم غير مسجل الدخول");

        var image = await _imageRepository.GetByIdAsync(request.ImageId,cancellationToken);
        if (image == null) return Result.NotFound("الصورة غير موجودة");

        var check = await _currentUserService.CheckOwnerAsync(userId, image.ProductId,cancellationToken);
        if (!check.IsSuccess) return check;

        var sameColor = await _imageRepository.GetByColorAsync(image.ProductId, image.Color);
        foreach (var i in sameColor) i.IsMain = (i.Id == request.ImageId);

        await _imageRepository.SaveChangesAsync();
        return Result.Success("تم التعديل");

    }

    
}
