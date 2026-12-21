using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Core.Enums
 {
    public enum enComplaintStatus
     {
        Pending = 0,  //الشكوىانفتحتولساماحدااشتغلعليها
        InProgress,  //صاحبالمتجرشافهاوعميعالجها
        Resolved,  //انحلت
        Closed //انغلقتنهائياً
    }
}
