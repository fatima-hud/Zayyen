using Zayyen.Application.Dto.Admin.Response;
using Zayyen.Application.Dto.Product.Response;

namespace Zayyen.Application.Products.Queries.GetProductDashboard
{
    public class GetProductDashboardQuery : IRequest<Result<ResponseProductDashboardDto>>
    {
        public int StoreId { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

       
    }
}