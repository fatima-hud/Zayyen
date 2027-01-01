using Zayyen.Application.Dto.Admin.Response;
namespace Zayyen.Application.Admins.Queries.GetStoreOrders;

public class GetStoreOrdersQuery : IRequest<Result<ResponseStoreOrdersDto>>
{
    public int StoreId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
