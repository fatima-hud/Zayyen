using Zayyen.Application.Dto.RequestStore.Response;

namespace Zayyen.Application.StoreRequests.Commands.UpdateStoreRequest;

public class UpdateStoreRequestCommand : IRequest<Result<ResponseUpdateRequestStoreDto>>
{
    public int StoreId { get; set; }
    public string? StoreName { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public TimeSpan? WorkingHoursStart { get; set; }
    public TimeSpan? WorkingHoursEnd { get; set; }
}
