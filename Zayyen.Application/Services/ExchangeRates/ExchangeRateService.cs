using Zayyen.Application.Dto.ExchangeRate;
using Zayyen.Core.Entity;
using Zayyen.Core.Results;
using Zayyen.Application.Abstacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zayyen.Application.Services.ExchangeRates
{
    public class ExchangeRateService : IExchangeRateService
    {
        private readonly IExchangeRateRepository _exchangeRateRepository;

        public ExchangeRateService(IExchangeRateRepository exchangeRateRepository)
        {
            _exchangeRateRepository = exchangeRateRepository;
        }

        public async Task<Result<ResponseRateDto>> Get()
        {
            var res = await _exchangeRateRepository.GetLastRateAsync();
            if (res == null)
            {
                return Result<ResponseRateDto>.NotFound("Notfoundrate");
            }

            var ret = new ResponseRateDto
            {
                Id = res.Id,
                CreatedAt = res.CreatedAt,
                UsdToSyp = res.UsdToSyp
            };

            return Result<ResponseRateDto>.Success(ret);
        }

        public async Task<Result<ResponseRateDto>> Update(RequestUpdateRateDto request, CancellationToken cancellationToken )
        {
            if (request.UsdToSyp <= 0)
            {
                return Result<ResponseRateDto>.BadRequest("Invalidrate");
            }

            var newRate = new ExchangeRate
            {
                UsdToSyp = request.UsdToSyp,
            };

            await _exchangeRateRepository.AddAsync(newRate,cancellationToken);

            var ret = new ResponseRateDto
            {
                Id = newRate.Id,
                CreatedAt = newRate.CreatedAt,
                UsdToSyp = newRate.UsdToSyp
            };

            return Result<ResponseRateDto>.Success(ret);
        }
    }
}