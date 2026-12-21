using Zayyen.Application.Abstacts;
using Zayyen.Application.Services.Admin;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Application.Services.AesEncryptions;
using Zayyen.Application.Services.CartItems;
using Zayyen.Application.Services.Categories;
using Zayyen.Application.Services.CheckoutsV2;
using Zayyen.Application.Services.Comments;
using Zayyen.Application.Services.Complaints;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.DeliveryFeeServices;
using Zayyen.Application.Services.DeliverySettings;
using Zayyen.Application.Services.Drivers;
using Zayyen.Application.Services.Emails;
using Zayyen.Application.Services.ExchangeRates;
using Zayyen.Application.Services.Images;
using Zayyen.Application.Services.Messages;
using Zayyen.Application.Services.OrderItems;
using Zayyen.Application.Services.Orders;
using Zayyen.Application.Services.OtpCodes;
using Zayyen.Application.Services.ProductColors;
using Zayyen.Application.Services.ProductImages;
using Zayyen.Application.Services.Products;
using Zayyen.Application.Services.ProductSizes;
using Zayyen.Application.Services.ProductVariants;
using Zayyen.Application.Services.Ratings;
using Zayyen.Application.Services.StoreCategories;
using Zayyen.Application.Services.StoreRequests;
using Zayyen.Application.Services.Stores;
using Zayyen.Application.Services.SuperAdmins;
using Zayyen.Application.Services.Users;
using Zayyen.Application.Services.Videos;
using Zayyen.Infrastructure.Abstracts;
using Zayyen.Infrastructure.Repositories;
namespace Zayyen.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {

            services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<ICartItemService, CartItemService>();
            services.AddScoped<ICartItemRepository, CartItemRepository>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderItemRepository, OrderItemRepository>();
            services.AddScoped<IOrderItemService, OrderItemService>();
            services.AddScoped<ICheckoutServiceV2, CheckoutServiceV2>();
            services.AddScoped<IRatingService, RatingService>();
            services.AddScoped<IRatingRepository, RatingRepository>();
            services.AddScoped<IStoreService, StoreService>();
            services.AddScoped<IStoreRepository, StoreRepository>();
            services.AddScoped<IComplaintRepository, ComplaintRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IComplaintService, ComplaintService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<ISuperAdminService, SuperAdminService>();
            services.AddScoped<IStoreRequestService, StoreRequestService>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();

            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IOtpCodeService, OtpCodeService>();
            services.AddScoped<IProductColorService, ProductColorService>();

            services.AddScoped<ICommentRepository, CommentRepository>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IStoreCategoryService, StoreCategoryService>();
            services.AddScoped<IStoreCategoryRepository, StoreCategoryRepository>();
            services.AddScoped<IAesEncryptionService, AesEncryptionService>();
            services.AddScoped<IProductSizeService, ProductSizeService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IVideoService, VideoService>();
            services.AddScoped<ISuperAdminRepository, SuperAdminRepository>();
            services.AddScoped<IStoreStatsRepository, StoreStatsRepository>();
            services.AddScoped<IExchangeRateRepository, ExchangeRateRepository>();
            services.AddScoped<IExchangeRateService, ExchangeRateService>();
            services.AddMemoryCache();
            services.AddScoped<IDeliverySettingsService, DeliverySettingsService>();
            services.AddScoped<IDeliveryFeeService, DeliveryFeeService>();
            services.AddScoped<IDeliverySettingRepository, DeliverySettingRepository>();
            services.AddScoped<IDriverService, DriverService>();
            services.AddScoped<IProductVariantRepository, ProductVariantRepository>();
            services.AddScoped<IProductVariantService, ProductVariantService>();
            services.AddScoped<IProductImageRepository, ProductImageRepository>();
            services.AddScoped<IProductImageService, ProductImageService>();
            services.AddHttpContextAccessor();

           services.AddScoped<
                ICurrentUserService,
                CurrentUserService>();
        }
    }
}
