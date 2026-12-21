using Zayyen.Core.DtoHelping.SuperAdmin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zayyen.Core.Entity;
namespace Zayyen.Application.Abstacts
 {
    public interface ISuperAdminRepository
     {
        Task <DashboardStatsDto > GetDashboardStatsAsync(string range = "30d");
        Task <DeliverySetting ? > GetDeliverySettingsAsync();
    }
}
