using Zayyen.Application.Dto.ExchangeRate;
using Zayyen.Core.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Services.ExchangeRates
 {
    public interface IExchangeRateService
     {
        Task <Result <ResponseRateDto >> Get();
        Task <Result <ResponseRateDto >> Update(RequestUpdateRateDto request, CancellationToken cancellationToken = default);
    }
}
