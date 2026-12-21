using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Core.DtoHelping.ClothingItem.Response
 {
    public class ResponseGetAllColorDto
     {
        public int Id {
            get;
            set;
        }
        //جديد:Idالصورةالرئيسيةللون(المفتاحبالواجهة)
        public string Color {
            get;
            set;
        }
         = string.Empty;
        public string ColorHexCode {
            get;
            set;
        }
         = string.Empty;
        public string Image {
            get;
            set;
        }
         = string.Empty;
        //جديد:رابطالصورةالرئيسيةللون
        public bool IsFoundProduct {
            get;
            set;
        }
    }
}
