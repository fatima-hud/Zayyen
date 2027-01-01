using Zayyen.Core.Entity;

namespace Zayyen.Application.StoreRequests.Commands.CancelStoreRequest;

public class CancelStoreRequestCommand : IRequest<Result>
{
    public int StoreId { get; set; }
}
