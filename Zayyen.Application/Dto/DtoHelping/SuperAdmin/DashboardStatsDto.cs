using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Core.DtoHelping.SuperAdmin
 {
    public class DashboardStatsDto
     {
        public List <OrderStatusCountDto > OrdersByStatus {
            get;
            set;
        }
         = new();
        public List <StoreSalesDto > SalesByStore {
            get;
            set;
        }
         = new();
        public List <OrdersPerDayDto > OrdersPerDay {
            get;
            set;
        }
         = new();
        public List <DeliveryTypeCountDto > PickupVsDelivery {
            get;
            set;
        }
         = new();
        public double ReturnRate {
            get;
            set;
        }
    }
    public record OrderStatusCountDto(string Status, int Count);
    public record StoreSalesDto(string StoreName, decimal Total, int OrdersCount);
    public record OrdersPerDayDto(string Date, int Count);
    public record DeliveryTypeCountDto(string Type, int Count);
}
