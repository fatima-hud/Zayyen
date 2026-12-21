using Zayyen.Core.Enums;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.Store.Request
 {
    public class RequestUpdateStoreInfoDto
     {
        [Required]
         public int StoreId {
            get;
            set;
        }
        public string ?StoreName {
            get;
            set;
        }
        public string ?Description {
            get;
            set;
        }
        public string ?Address {
            get;
            set;
        }
        //publicdecimal?Latitude{get;set;}
        //publicdecimal?Longitude{get;set;}
        public TimeSpan ?WorkingHoursStart {
            get;
            set;
        }
        public TimeSpan ?WorkingHoursEnd {
            get;
            set;
        }
        public string ?PhoneNumber {
            get;
            set;
        }
    }
}
