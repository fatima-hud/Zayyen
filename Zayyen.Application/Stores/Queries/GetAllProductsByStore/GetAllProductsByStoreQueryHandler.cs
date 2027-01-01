using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Services.Images;

namespace Zayyen.Application.Stores.Queries.GetAllProductsByStore
{
    public class GetAllProductsByStoreQueryHandler : IRequestHandler<GetAllProductsByStoreQuery, Result<List<ResponseGetProductDto>>>
    {

        private readonly IStoreRepository _storeRepository;
        private readonly IProductRepository _productRepository;

        public GetAllProductsByStoreQueryHandler(IStoreRepository storeRepository, IProductRepository productRepository)
        {
            _storeRepository = storeRepository;
            _productRepository = productRepository;
        }

        public async Task<Result<List<ResponseGetProductDto>>> Handle(GetAllProductsByStoreQuery command, CancellationToken cancellationToken)
        {
            var storeId = command.StoreId;


            var store = await _storeRepository.GetByIdAsync(storeId, cancellationToken);
            if (store == null || store.IsDeleted)
            {
                return Result<List<ResponseGetProductDto>>.NotFound("المتجر غير موجود");
            }

            var ret = new List<ResponseGetProductDto>();
            var products = await _productRepository.GetAllProductByStoreAsync(storeId);
            if (products == null)
            {
                return Result<List<ResponseGetProductDto>>.Success(ret);
            }

            foreach (var product in products)
            {
                var rating = await _productRepository.GetRatingAsync(product.Id,cancellationToken);
                var res = new ResponseGetProductDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Image = product.Image,
                    CategoryId = product.CategoryId,
                    Description = product.Description,
                    DiscountStartDate = product.DiscountStartDate,
                    DiscountEndDate = product.DiscountEndDate,
                    DiscountPercentage = product.DiscountPercentage,
                    PriceAfterDiscount = product.PriceAfterDiscount,
                    Rating = rating,
                    Price = product.Price
                };
                ret.Add(res);
            }

            return Result<List<ResponseGetProductDto>>.Success(ret);
        }


    }
}
