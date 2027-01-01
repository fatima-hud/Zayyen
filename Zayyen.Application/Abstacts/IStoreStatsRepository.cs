using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zayyen.Application.Dto.Admin.Response;

namespace Zayyen.Application.Abstacts
 {
    public interface IStoreStatsRepository
     {
        Task <ResponseStoreStatsDto > GetStoreStatsAsync(int storeId, int days = 30);
    }
}
