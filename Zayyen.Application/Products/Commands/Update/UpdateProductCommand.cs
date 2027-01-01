using Microsoft.AspNetCore.Http;
using Zayyen.Application.Dto.Product.Response;

namespace Zayyen.Application.Products.Commands.Update
{
    public class UpdateProductCommand : IRequest<Result<ResponseUpdateProductDto>>
    {
        public int ProductId { get; set; }
        public decimal? Price { get; set; }
        public int? CategoryId { get; set; }
        public int? DiscountPercentage { get; set; }
        public IFormFile? Image { get; set; }
        public DateTime? DiscountStartDate { get; set; }
        public DateTime? DiscountEndDate { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public enOccasion? Occasion { get; set; }
     
    }
}
