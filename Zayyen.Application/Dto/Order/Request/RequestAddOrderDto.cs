namespace Zayyen.Application.Dto.Order.Request
 {
    public class RequestAddOrderDto
     {
        public string Address {
            get;
            set;
        }
        public bool IsPickup {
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
    }
}
