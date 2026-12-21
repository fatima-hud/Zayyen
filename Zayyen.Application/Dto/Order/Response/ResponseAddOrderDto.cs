using Zayyen.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.Order.Response
 {
    public class ResponseAddOrderDto
     {
        public int Id {
            get;
            set;
        }
        public string UserId {
            get;
            set;
        }
        public string FullName {
            get;
            set;
        }
        public string PhoneNumber {
            get;
            set;
        }
        public string Address {
            get;
            set;
        }
        public decimal TotalPrice {
            get;
            set;
        }
        public DateTime CreatedAt {
            get;
            set;
        }
        public enOrderStatus Status {
            get;
            set;
        }
        public bool IsPickup {
            get;
            set;
        }
        public DateTime ?DeliveredAt {
            get;
            set;
        }
        public double ?Latitude {
            get;
            set;
        }
        public double ?Longitude {
            get;
            set;
        }
        public decimal ?DeliveryFee {
            get;
            set;
        }
        public decimal ?FinalTotal {
            get;
            set;
        }
        public bool AllReturned {
            get;
            set;
        }
        public string ?DriverId {
            get;
            set;
        }
        public string ?DriverName {
            get;
            set;
        }
    }
}
