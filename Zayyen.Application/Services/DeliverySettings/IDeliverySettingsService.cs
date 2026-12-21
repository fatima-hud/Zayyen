using Zayyen.Application.Dto.DeliverySettings;
using Zayyen.Application.Dto.DeliverySettingsDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Services.DeliverySettings
 {
    public interface IDeliverySettingsService
     {
        Task <DeliveryOptions > GetOptionsAsync();
        Task <DeliverySettingsDto > GetAsync();
        Task <(bool Ok, string ?Error, DeliverySettingsDto ?Data) > UpdateAsync(UpdateDeliverySettingsDto dto, CancellationToken cancellationToken = default);
    }
}
