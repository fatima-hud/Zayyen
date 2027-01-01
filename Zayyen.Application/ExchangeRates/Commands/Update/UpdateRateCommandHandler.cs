using Zayyen.Application.Dto.ExchangeRate;
using Zayyen.Core.Entity;

namespace Zayyen.Application.ExchangeRates.Commands.Update;

public class UpdateRateCommandHandler : IRequestHandler<UpdateRateCommand, Result<ResponseRateDto>>
{
    private readonly IExchangeRateRepository _exchangeRateRepository;

    public UpdateRateCommandHandler(
        IExchangeRateRepository exchangeRateRepository)
    {
        _exchangeRateRepository = exchangeRateRepository;
    }

    public async Task<Result<ResponseRateDto>> Handle(UpdateRateCommand request, CancellationToken cancellationToken)
    {
        if (request.UsdToSyp <= 0)
            return Result<ResponseRateDto>.BadRequest("Invalidrate");

        var newRate = new ExchangeRate
        {
            UsdToSyp = request.UsdToSyp,
        };

        await _exchangeRateRepository.AddAsync(newRate, cancellationToken);

        var ret = new ResponseRateDto
        {
            Id = newRate.Id,
            CreatedAt = newRate.CreatedAt,
            UsdToSyp = newRate.UsdToSyp
        };

        return Result<ResponseRateDto>.Success(ret);
    }
}
