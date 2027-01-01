using Zayyen.Application.Dto.ClothingItem.Response;
using Zayyen.Core.Entity;

namespace Zayyen.Application.ProductColors.Queries.GetAllProductInventoryAlertQuery;

public sealed class GetAllProductInventoryAlertQueryHandler : IRequestHandler<GetAllProductInventoryAlertQuery, Result<List<ResponseInventoryAlertDto>>>
{
    private readonly IProductVariantRepository _productVariantRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly UserManager<User> _userManager;

    public GetAllProductInventoryAlertQueryHandler(
        IProductVariantRepository productVariantRepository,
        IStoreRepository storeRepository,
        UserManager<User> userManager)
    {
        _productVariantRepository = productVariantRepository;
        _storeRepository = storeRepository;
        _userManager = userManager;
    }

    public async Task<Result<List<ResponseInventoryAlertDto>>> Handle(GetAllProductInventoryAlertQuery command, CancellationToken cancellationToken)
    {
        var userId = command.userId;

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
            return Result<List<ResponseInventoryAlertDto>>.NotFound("المستخدم غير موجود");
        if (user.IsBanned)
            return Result<List<ResponseInventoryAlertDto>>.BadRequest("المستخدم محظور");

        var store = await _storeRepository.GetStoreByAdminAsync(userId, command.storeId, cancellationToken);
        if (store == null)
            return Result<List<ResponseInventoryAlertDto>>.NotFound("المتجر غير موجود");

        var variants = await _productVariantRepository.GetProductInventoryAlertAsync(store.Id);
       

        var ret = variants.Select(x => new ResponseInventoryAlertDto
        {
            Id = x.Id,
            ProductId = x.ProductId, // ← كان x.ProductColor.ProductId
            Color = x.Color, // ← كان x.ProductColor.Color
            ColorHexCode = x.ColorHexCode,
            Quantity = x.Quantity,
            Size = x.Size,
        }).ToList();

        return Result<List<ResponseInventoryAlertDto>>.Success(ret);

    }
}
