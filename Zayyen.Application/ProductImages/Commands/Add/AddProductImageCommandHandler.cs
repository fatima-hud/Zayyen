using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.Images;
using Zayyen.Core.Entity;

namespace Zayyen.Application.ProductImages.Commands.Add;

public class AddProductImageCommandHandler : IRequestHandler<AddProductImageCommand, Result<ResponseProductImageDto>>
{
    private readonly IProductImageRepository _imageRepository;
    private readonly IProductRepository _productRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly UserManager<User> _userManager;
    private readonly IImageService _imageService;
    private readonly ICurrentUserService _currentUserService;

    public AddProductImageCommandHandler(
        IProductImageRepository imageRepository,
        IProductRepository productRepository,
        IStoreRepository storeRepository,
        UserManager<User> userManager,
        IImageService imageService,
        ICurrentUserService currentUserService)
    {
        _imageRepository = imageRepository;
        _productRepository = productRepository;
        _storeRepository = storeRepository;
        _userManager = userManager;
        _imageService = imageService;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseProductImageDto>> Handle(AddProductImageCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseProductImageDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var check =await _currentUserService.CheckOwnerAsync(userId, request.ProductId, cancellationToken);
        if (!check.IsSuccess) return Result<ResponseProductImageDto>.BadRequest("لا يمكن تنفيذ العملية");

        var color = request.Color.ToLower().Trim();
        var existing = await _imageRepository.GetByColorAsync(request.ProductId, color);
        if (existing.Count == 0)
            return Result<ResponseProductImageDto>.NotFound("اللون غير موجود، أضيفيه أولاً");

        var uploaded = await _imageService.UploadImageAsync(request.Image, cancellationToken);
        if (uploaded == null)
            return Result<ResponseProductImageDto>.BadRequest("لا يمكن رفع الصورة");

        var img = new ProductImage
        {
            ProductId = request.ProductId,
            Color = color,
            ColorHexCode = existing[0].ColorHexCode,
            ImageUrl = uploaded.Value,
            IsMain = false,
            SortOrder = existing.Max(e => e.SortOrder) + 1
        };

        await _imageRepository.AddAsync(img, cancellationToken);
        return Result<ResponseProductImageDto>.Success(Map(img));

    }

    private static ResponseProductImageDto Map(ProductImage i) => new()
    {
        Id = i.Id,
        ProductId = i.ProductId,
        Color = i.Color,
        ColorHexCode = i.ColorHexCode,
        ImageUrl = i.ImageUrl,
        IsMain = i.IsMain,
        SortOrder = i.SortOrder
    };

   
}
