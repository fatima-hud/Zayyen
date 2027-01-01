using Zayyen.Application.Dto.Checkout.Response;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Checkouts.Commands.CancelOrder;

public sealed class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand, Result<ResponseCancelOrderDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IProductVariantRepository _productVariantRepository;
    private readonly IAesEncryptionService _aesEncryptionService;
    private readonly ICurrentUserService _currentUserService;

    public CancelOrderCommandHandler(UserManager<User> userManager, IOrderRepository orderRepository, IOrderItemRepository orderItemRepository, IProductVariantRepository productVariantRepository, IAesEncryptionService aesEncryptionService, ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _productVariantRepository = productVariantRepository;
        _aesEncryptionService = aesEncryptionService;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseCancelOrderDto>> Handle(CancelOrderCommand command, CancellationToken cancellationToken)
    {
        var trans = await _orderRepository.BeginTransactionAsync();
        try
        {
            var userId = _currentUserService.UserId;
            if(userId is null)
            {
                return Result<ResponseCancelOrderDto>.UnAuthorized("user not authorize");
            }
            var orderId = command.OrderId;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
            {
                await trans.RollbackAsync();
                return Result<ResponseCancelOrderDto>.NotFound("المستخدم غير موجود");
            }
            if (user.IsBanned)
            {
                await trans.RollbackAsync();
                return Result<ResponseCancelOrderDto>.BadRequest("المستخدم محظور");
            }

            var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
            if (order == null)
            {
                await trans.RollbackAsync();
                return Result<ResponseCancelOrderDto>.NotFound("الطلب غير موجود");
            }
            if (order.UserId != userId)
            {
                await trans.RollbackAsync();
                return Result<ResponseCancelOrderDto>.BadRequest("المستخدم ليس صاحب الطلب");
            }
            if (order.Status != enOrderStatus.Processing)
            {
                await trans.RollbackAsync();
                return Result<ResponseCancelOrderDto>.BadRequest("لا يمكن الغاء الطلب");
            }

            var orderItems = await _orderItemRepository.GetOrderItemsAsync(orderId);
            if (!orderItems.Any())
            {
                await trans.RollbackAsync();
                return Result<ResponseCancelOrderDto>.NotFound("لا يوجد عناصر للطلب");
            }

            // إرجاع المخزون
            foreach (var item in orderItems)
            {
                var stockItem = await _productVariantRepository.GetProductSizeByProductColorAndSizeAsync(item.ProductId, item.Color, item.Size);
                if (stockItem != null) stockItem.Quantity += item.Quantity;
            }

            order.Status = enOrderStatus.Cancelled;
            // نفس الـ DbContext، فهالحفظ بيحفظ المخزون وحالة الطلب معاً
            await _productVariantRepository.SaveChangesAsync();

            var responseOrder = new ResponseAddOrderDto
            {
                Id = order.Id,
                Address = _aesEncryptionService.Decrypt(order.Address),
                UserId = userId,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                CreatedAt = order.CreatedAt,
                Status = order.Status,
                DeliveryFee = order.DeliveryFee,
                TotalPrice = order.TotalPrice
            };

            var res = new ResponseCancelOrderDto
            {
                Order = responseOrder
                // Payment: null
            };

            await trans.CommitAsync(cancellationToken);
            return Result<ResponseCancelOrderDto>.Success(res);
        }
        catch (Exception ex)
        {
            await trans.RollbackAsync();
            return Result<ResponseCancelOrderDto>.Failure($"خطا داخلي {ex.Message}");
        }

    }
}
