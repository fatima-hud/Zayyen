using Zayyen.Application.Dto.Order.Response;

namespace Zayyen.Application.Checkouts.Commands.UpdateOrderStatus;

public sealed class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, Result<ResponseAddOrderDto>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IProductVariantRepository _productVariantRepository;

    public UpdateOrderStatusCommandHandler(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository,
        IProductVariantRepository productVariantRepository)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
        _productVariantRepository = productVariantRepository;
    }

    public async Task<Result<ResponseAddOrderDto>> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var trans = await _orderRepository.BeginTransactionAsync();
        try
        {
          
            

            var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
            if (order == null)
            {
                await trans.RollbackAsync();
                return Result<ResponseAddOrderDto>.NotFound("الطلب غير موجود");
            }

         
            var allowed =
                (order.IsPickup && order.Status == enOrderStatus.Processing && request.Status == enOrderStatus.Delivered) ||
                ((order.Status == enOrderStatus.Processing || order.Status == enOrderStatus.OutOfDelivery)
                 && request.Status == enOrderStatus.Cancelled);

            if (!allowed)
            {
                await trans.RollbackAsync();
                var msg = !order.IsPickup && request.Status != enOrderStatus.Cancelled
                    ? "طلبات التوصيل بيبدأها ويسلّمها السائق بعد تحديد حالة القطع"
                    : "انتقال الحالة غير مسموح";
                return Result<ResponseAddOrderDto>.BadRequest(msg);
            }

          
            if (request.Status == enOrderStatus.Delivered)
            {
                var items = await _orderItemRepository.GetOrderItemsAsync(request.OrderId);
                foreach (var it in items)
                    it.FulfillmentStatus = ItemFulfillmentStatus.Kept;

                order.FinalTotal = order.TotalPrice;
                order.AllReturned = false;
                order.DeliveredAt = DateTime.UtcNow;
            }

         
            if (request.Status == enOrderStatus.Cancelled)
            {
                var orderItems = await _orderItemRepository.GetOrderItemsAsync(request.OrderId);
                foreach (var item in orderItems.Where(i => i.FulfillmentStatus != ItemFulfillmentStatus.Returned))
                {
                    var stockItem = await _productVariantRepository.GetProductSizeByProductColorAndSizeAsync(item.ProductId, item.Color, item.Size);
                    if (stockItem != null) stockItem.Quantity += item.Quantity;
                }
            }

            order.Status = request.Status;
            await _productVariantRepository.SaveChangesAsync();

            await trans.CommitAsync(cancellationToken);
            return Result<ResponseAddOrderDto>.Success(new ResponseAddOrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                CreatedAt = order.CreatedAt,
                Status = order.Status,
                TotalPrice = order.FinalTotal ?? order.TotalPrice,
                DeliveryFee = order.DeliveryFee,
                FinalTotal = order.FinalTotal,
                AllReturned = order.AllReturned
            });
        }
        catch (Exception ex)
        {
            await trans.RollbackAsync();
            return Result<ResponseAddOrderDto>.Failure($"خطا داخلي {ex.Message}");
        }

    }
}
