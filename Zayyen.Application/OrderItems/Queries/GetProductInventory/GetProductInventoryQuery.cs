using Zayyen.Application.Dto.ProductInventory;

namespace Zayyen.Application.OrderItems.Queries.GetProductInventory;

public class GetProductInventoryQuery : IRequest<Result<List<ResponseGetOrderDetailesDto>>>
{
    public int StoreId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
