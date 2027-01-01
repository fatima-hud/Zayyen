using Zayyen.Application.Dto.DeliverySettingsDto;

namespace Zayyen.Application.DeliverySettings.Queries.Get;

public class GetDeliverySettingsQueryHandler : IRequestHandler<GetDeliverySettingsQuery, Result<DeliverySettingsDto>>
{
    private readonly ISuperAdminRepository _superAdminRepository;

    public GetDeliverySettingsQueryHandler(
        ISuperAdminRepository superAdminRepository)
    {
        _superAdminRepository = superAdminRepository;
    }

    public async Task<Result<DeliverySettingsDto>> Handle(GetDeliverySettingsQuery request, CancellationToken cancellationToken)
    {
        var s = await _superAdminRepository.GetDeliverySettingsAsync() ?? DeliverySettingsMapping.Defaults();
        return Result<DeliverySettingsDto>.Success(DeliverySettingsMapping.ToDto(s));
    }
}
