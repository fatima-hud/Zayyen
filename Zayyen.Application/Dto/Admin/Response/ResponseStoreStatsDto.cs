namespace Zayyen.Application.Dto.Admin.Response
{
    public class ResponseStoreStatsDto
    {
        public decimal TotalSales { get; set; }

        public int OrdersCount { get; set; }

        public int ProcessingCount { get; set; }

        public decimal AvgOrderValue { get; set; }

        public List<SalesPerDayDto> SalesPerDay { get; set; } = new();

        public List<OrdersByStatusDto> OrdersByStatus { get; set; } = new();

        public List<TopProductDto> TopProducts { get; set; } = new();
    }

    public class SalesPerDayDto
    {
        public string Date { get; set; } = string.Empty;

        public decimal Total { get; set; }
    }

    public class OrdersByStatusDto
    {
        public string Status { get; set; } = string.Empty;

        public int Count { get; set; }
    }

    public class TopProductDto
    {
        public int ProductId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string? Image { get; set; }
    }
}