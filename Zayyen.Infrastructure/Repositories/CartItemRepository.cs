
using Zayyen.Application.Dto.CartItem.Response;
namespace Zayyen.Infrastructure.Repositories
{
    public class CartItemRepository : GenericRepositoryAsync<CartItem>, ICartItemRepository
    {
        public CartItemRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
      
        public async Task<CartItem> GetExistingItemAsync(int cartId, int productVariantId,CancellationToken cancellationToken)
        {
           var res= await _dbContext.CartItems
            .FirstOrDefaultAsync(e => e.ProductVariantId == productVariantId && e.CartId == cartId,cancellationToken);
            return res;
        }
        public async Task<List<ResponseGetCartItemDto>> GetCartItemsByCartIdAsync(int cartId,CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            return await _dbContext.CartItems
            .AsNoTracking()
            .Where(e => e.CartId == cartId)
            .Select(e => new ResponseGetCartItemDto
            {
                CartItemId = e.Id,
            
                ProductVariantId = e.ProductVariantId,
                ProductId = e.ProductVariant.ProductId,
                Color = e.ProductVariant.Color,
                ColorHexCode = e.ProductVariant.ColorHexCode,
                Size = e.ProductVariant.Size,
                Quantity = e.Quantity,
                Price = e.ProductVariant.Product.Price,
                PriceAfterDiscount =
                e.ProductVariant.Product.DiscountPercentage.HasValue
                 && e.ProductVariant.Product.DiscountStartDate.HasValue
                 && e.ProductVariant.Product.DiscountEndDate.HasValue
                 && e.ProductVariant.Product.DiscountStartDate <= now
                 && e.ProductVariant.Product.DiscountEndDate >= now
                 ? e.ProductVariant.Product.Price
                 - (e.ProductVariant.Product.Price
                 * e.ProductVariant.Product.DiscountPercentage.Value / 100m)
                 : e.ProductVariant.Product.Price,
                StoreId = e.ProductVariant.Product.StoreId,
                StoreName = e.ProductVariant.Product.Store.StoreName,
               
                ProductImage =
                e.ProductVariant.Product.ProductImages
                .Where(i => !i.IsDeleted && i.Color == e.ProductVariant.Color)
                .OrderByDescending(i => i.IsMain)
                .ThenBy(i => i.SortOrder)
                .Select(i => i.ImageUrl)
                .FirstOrDefault()
                 ?? e.ProductVariant.Product.Image
            }
            )
            .ToListAsync(cancellationToken);
        }
        public async Task<decimal> GetTotalPriceAsync(int cartId,CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            return await _dbContext.CartItems
            .AsNoTracking()
            .Where(e => e.CartId == cartId)
            .SumAsync(e =>
            (
            e.ProductVariant.Product.DiscountPercentage.HasValue
             && e.ProductVariant.Product.DiscountStartDate.HasValue
             && e.ProductVariant.Product.DiscountEndDate.HasValue
             && e.ProductVariant.Product.DiscountStartDate <= now
             && e.ProductVariant.Product.DiscountEndDate >= now
            )
             ? (e.ProductVariant.Product.Price
             - (e.ProductVariant.Product.Price
             * e.ProductVariant.Product.DiscountPercentage.Value / 100m)) * e.Quantity
             : e.ProductVariant.Product.Price * e.Quantity,cancellationToken
            );
        }
        public async Task<List<CartItem>> GetItemsByListIdsAsync(int cartId, List<int> itemsIds,CancellationToken cancellationToken)
        {
            return await _dbContext.CartItems
            .Where(e => e.CartId == cartId && itemsIds.Contains(e.Id))
            .ToListAsync(cancellationToken);
        }
        public async Task<List<IGrouping<int, CartItem>>> GroupingItemsForStoresAsync(int cartId,CancellationToken cancellationToken)
        {
            return await _dbContext.CartItems
            .Where(e => e.CartId == cartId)
            .Include(x => x.ProductVariant).ThenInclude(x => x.Product)
            .GroupBy(x => x.ProductVariant.Product.StoreId)
            .ToListAsync(cancellationToken);
        }
    }
}
