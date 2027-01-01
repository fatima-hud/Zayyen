using Zayyen.Application.Dto.Store.Response;

namespace Zayyen.Application.Stores.Commands.UpdateStore
{
    public class UpdateStoreCommand : IRequest<Result<ResponseStoreDto>>
    {
        public int StoreId { get; set; }

        public string? StoreName { get; set; }

        public string? Description { get; set; }

        public string? Address { get; set; }

        public TimeSpan? WorkingHoursStart { get; set; }

        public TimeSpan? WorkingHoursEnd { get; set; }

        public string? PhoneNumber { get; set; }
    }
}

