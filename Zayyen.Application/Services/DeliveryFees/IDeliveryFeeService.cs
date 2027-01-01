using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zayyen.Application.Dto.DeliverySettings;
namespace Zayyen.Application.Services.DeliveryFees
 {
    public interface IDeliveryFeeService
     {
        Task <DeliveryFeeResponseDto>EstimateAsync(DeliveryFeeRequestDto dto,CancellationToken cancellationToken);
    }
}
