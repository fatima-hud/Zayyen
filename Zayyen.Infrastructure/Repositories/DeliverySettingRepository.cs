namespace Zayyen.Infrastructure.Repositories
{
    public class DeliverySettingRepository : GenericRepositoryAsync<DeliverySetting>, IDeliverySettingRepository
    {
        public DeliverySettingRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
