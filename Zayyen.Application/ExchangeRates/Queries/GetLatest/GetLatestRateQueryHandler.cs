using Zayyen.Application.Dto.ExchangeRate;

namespace Zayyen.Application.ExchangeRates.Queries.GetLatest;

public class GetLatestRateQueryHandler : IRequestHandler<GetLatestRateQuery, Result<ResponseRateDto>>
{
    private readonly IExchangeRateRepository _exchangeRateRepository;

    public GetLatestRateQueryHandler(
        IExchangeRateRepository exchangeRateRepository)
    {
        _exchangeRateRepository = exchangeRateRepository;
    }

    public async Task<Result<ResponseRateDto>> Handle(GetLatestRateQuery request, CancellationToken cancellationToken)
    {
        var res = await _exchangeRateRepository.GetLastRateAsync(cancellationToken);
        if (res == null)
            return Result<ResponseRateDto>.NotFound("Notfoundrate");

        var ret = new ResponseRateDto
        {
            Id = res.Id,
            CreatedAt = res.CreatedAt,
            UsdToSyp = res.UsdToSyp
        };

        return Result<ResponseRateDto>.Success(ret);
    }
}
