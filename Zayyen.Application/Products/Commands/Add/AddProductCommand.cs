using Microsoft.AspNetCore.Http;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Zayyen.Application.Dto.Product.Response;
namespace Zayyen.Application.Products.Commands.Add
{
    public sealed record AddProductCommand : IRequest<Result<ResponseProductDetailsDto>>
    {
        public int StoreId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public enSeason Season { get; set; }
        public enGender Gender { get; set; }
        public enType Type { get; set; }
        public IFormFile Image { get; set; } = null!;
        public int CategoryId { get; set; }
        public enOccasion Occasion { get; set; }
        public decimal? DiscountPrecentage { get; set; }
        public DateTime? DiscountStartDate { get; set; }
        public DateTime? DiscountEndDate { get; set; }
    }

}

