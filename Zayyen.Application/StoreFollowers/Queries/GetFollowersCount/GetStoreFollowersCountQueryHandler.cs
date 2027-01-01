
namespace Zayyen.Application.StoreFollowers.Queries.GetFollowersCount;

public class GetStoreFollowersCountQueryHandler : IRequestHandler<GetStoreFollowersCountQuery, Result<int>>
{
    private readonly IStoreFollowerRepository _storeFollowerRepository;
    private readonly IStoreRepository _storeRepository;

    public GetStoreFollowersCountQueryHandler(
        IStoreFollowerRepository storeFollowerRepository,
        IStoreRepository storeRepository)
    {
        _storeFollowerRepository = storeFollowerRepository;
        _storeRepository = storeRepository;
    }

    public async Task<Result<int>> Handle(GetStoreFollowersCountQuery request, CancellationToken cancellationToken)
    {
        var store = await _storeRepository.GetByIdAsync(request.StoreId,cancellationToken);
        if (store == null)
        {
            return Result<int>.NotFound("المتجر غير موجود");
        }

        var res = await _storeFollowerRepository.GetStoreFollowersCountAsync(request.StoreId);
        return Result<int>.Success(res);

    }
}
