using Zayyen.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.Product.Request
 {
    public class SearchProductsDto
     {
        public string ?Keyword {
            get;
            set;
        }
        //كلمةالبحث(اسم/وصف/لون)
        public enType ?Type {
            get;
            set;
        }
        //نوعالقطعة
        public string ?Color {
            get;
            set;
        }
        //اللون
        public enSize ?Size {
            get;
            set;
        }
        //المقاس
        public decimal ?MinPrice {
            get;
            set;
        }
        //أقلسعر(بعدالخصم)
        public decimal ?MaxPrice {
            get;
            set;
        }
        //أعلىسعر(بعدالخصم)
    }
}
