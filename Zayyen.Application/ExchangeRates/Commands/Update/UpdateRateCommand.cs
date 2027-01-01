using Zayyen.Application.Dto.ExchangeRate;
using Zayyen.Core.Entity;

namespace Zayyen.Application.ExchangeRates.Commands.Update;

public class UpdateRateCommand : IRequest<Result<ResponseRateDto>>
{
    public decimal UsdToSyp { get; set; }
}
