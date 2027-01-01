using Zayyen.Application.Dto.DeliverySettings;
using Zayyen.Core.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Services.DeliveryFeeServices
 {
    public interface IDeliveryFeeService
     {
        Task <Result <DeliveryFeeResponseDto >> EstimateAsync(DeliveryFeeRequestDto dto,CancellationToken cancellationToken);
    }
}
