using System;
using System.Collections.Generic;
using System.Text;
namespace Zayyen.Application.Dto.Order.Response
 {
    public class ResponseOrderTrackingDto
     {
        public int OrderId {
            get;
            set;
        }
        public string Status {
            get;
            set;
        }
         = string.Empty;
        //Processing/OutOfDelivery/Delivered/Cancelled
        public bool IsPickup {
            get;
            set;
        }
        //استلاممنالمتجر:مافيمسارتوصيل
        public DateTime CreatedAt {
            get;
            set;
        }
        public DateTime ?DeliveredAt {
            get;
            set;
        }
        public decimal DeliveryFee {
            get;
            set;
        }
        //موقعالتسليم(الزبونة)
        public string ?Address {
            get;
            set;
        }
        public double ?CustomerLatitude {
            get;
            set;
        }
        public double ?CustomerLongitude {
            get;
            set;
        }
        public double ?DriverLatitude {
            get;
            set;
        }
        public double ?DriverLongitude {
            get;
            set;
        }
        //محطاتالاستلام(متجرلكلمحطة)
        public List <TrackingStopDto > Stops {
            get;
            set;
        }
         = new();
    }
    public class TrackingStopDto
     {
        public int StoreId {
            get;
            set;
        }
        public string StoreName {
            get;
            set;
        }
         = string.Empty;
        public double ?Latitude {
            get;
            set;
        }
        public double ?Longitude {
            get;
            set;
        }
        public int ItemsCount {
            get;
            set;
        }
        //مجموعالقطعمنهالمتجر
    }
}
