namespace Zayyen.Application.Dto.Admin.Response
{
    public class ResponseProductDashboardDto
    {
        public List<ResponseGetProductsByAdminDto> Products { get; set; } = null!;

        public int TotalProductsCount { get; set; }
    }
}