using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Infrastructure.Abstracts;


namespace Zayyen.Application.SuperAdmins.Queries.GetOrdersByFilter
{
    public class GetOrdersByFilterQueryHandler : IRequestHandler<GetOrdersByFilterQuery, Result<List<ResponseAddOrderDto>>>
    {

      
        private readonly IOrderRepository _orderRepository;
        private readonly IAesEncryptionService _aesEncryptionService;

        public GetOrdersByFilterQueryHandler(IOrderRepository orderRepository, IAesEncryptionService aesEncryptionService)
        {
            _orderRepository = orderRepository;
            _aesEncryptionService = aesEncryptionService;
        }

        public async Task<Result<List<ResponseAddOrderDto>>> Handle(GetOrdersByFilterQuery command, CancellationToken cancellationToken)
        {
            var orderStatus = command.OrderStatus;
            var pageNumber = command.PageNumber;
            var pageSize = command.PageSize;
            var isPickup = command.IsPickup;

            var res = await _orderRepository.GetAllFilterOrdersAsync(orderStatus, pageNumber, pageSize, isPickup);
            if (!res.Any())
            {
                return Result<List<ResponseAddOrderDto>>.Success(new List<ResponseAddOrderDto>());
            }

            var ret = res.Select(o =>
            {
                var isActiveDelivery = !o.IsPickup &&
                    (o.Status == enOrderStatus.Processing || o.Status == enOrderStatus.OutOfDelivery);
                return new ResponseAddOrderDto
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    CreatedAt = o.CreatedAt,
                    // اسم الزبونة (مو السائق)
                    FullName = o.User != null ? $"{o.User.FirstName} {o.User.LastName}".Trim() : "",
                    PhoneNumber = o.User?.PhoneNumber,
                    Address = DecryptSafe(o.Address),
                    DeliveredAt = o.DeliveredAt,
                    Status = o.Status,
                    IsPickup = o.IsPickup,
                    TotalPrice = o.Status == enOrderStatus.Delivered && o.FinalTotal != null
                        ? o.FinalTotal.Value
                        : o.TotalPrice + o.DeliveryFee,
                    DeliveryFee = o.DeliveryFee,
                    FinalTotal = o.FinalTotal,
                    AllReturned = o.AllReturned,
                    DriverId = o.DriverId,
                    DriverName = o.Driver != null ? $"{o.Driver.FirstName} {o.Driver.LastName}".Trim() : null,
                    Latitude = isActiveDelivery ? o.Latitude : null,
                    Longitude = isActiveDelivery ? o.Longitude : null
                };
            });

            return Result<List<ResponseAddOrderDto>>.Success(ret.ToList());
        }

        private string DecryptSafe(string? s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            try
            {
                return _aesEncryptionService.Decrypt(s);
            }
            catch
            {
                return s;
            }
        }
    }
}
