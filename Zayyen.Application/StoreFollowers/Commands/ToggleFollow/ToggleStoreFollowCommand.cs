using Zayyen.Application.Dto.StoreFollower.Response;

namespace Zayyen.Application.StoreFollowers.Commands.ToggleFollow;

public class ToggleStoreFollowCommand : IRequest<Result<ResponseGetStoreFollowerDto>>
{
    public int StoreId { get; set; }
}
