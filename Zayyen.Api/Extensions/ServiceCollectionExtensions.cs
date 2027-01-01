using Zayyen.Application.Abstacts;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Application.Services.AesEncryptions;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.DeliveryFeeServices;
using Zayyen.Application.Services.DeliverySettings;
using Zayyen.Application.Services.Emails;
using Zayyen.Application.Services.Images;
using Zayyen.Infrastructure.Abstracts;
using Zayyen.Infrastructure.Repositories;
namespace Zayyen.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {

            services.AddScoped<IUserRepository, UserRepository>();


            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICartRepository, CartRepository>();

            services.AddScoped<ICartItemRepository, CartItemRepository>();

            services.AddScoped<ICategoryRepository, CategoryRepository>();

            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderItemRepository, OrderItemRepository>();

            services.AddScoped<IRatingRepository, RatingRepository>();

            services.AddScoped<IStoreRepository, StoreRepository>();
            services.AddScoped<IComplaintRepository, ComplaintRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();

            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<IRoleRepository, RoleRepository>();


            services.AddScoped<IDocumentRepository, DocumentRepository>();

            services.AddScoped<IEmailService, EmailService>();


            services.AddScoped<ICommentRepository, CommentRepository>();

            services.AddScoped<IStoreCategoryRepository, StoreCategoryRepository>();
            services.AddScoped<IAesEncryptionService, AesEncryptionService>();

            services.AddScoped<ISuperAdminRepository, SuperAdminRepository>();
            services.AddScoped<IStoreStatsRepository, StoreStatsRepository>();
            services.AddScoped<IExchangeRateRepository, ExchangeRateRepository>();

            services.AddMemoryCache();
            services.AddScoped<IDeliverySettingsService, DeliverySettingsService>();
            services.AddScoped<IDeliveryFeeService, DeliveryFeeService>();
            services.AddScoped<IDeliverySettingRepository, DeliverySettingRepository>();

            services.AddScoped<IProductVariantRepository, ProductVariantRepository>();

            services.AddScoped<IProductImageRepository, ProductImageRepository>();
            services.AddScoped<IStoreFollowerRepository, StoreFollowerRepository>();

            services.AddHttpContextAccessor();

            services.AddScoped<
                 ICurrentUserService,
                 CurrentUserService>();
        }
    }
}
