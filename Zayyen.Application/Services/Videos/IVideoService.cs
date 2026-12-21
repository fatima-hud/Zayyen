using Zayyen.Core.Results;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Services.Videos
 {
    public interface IVideoService
     {
        Task <Result <string >> UploadVideoAsync(IFormFile file);
        Task <Result > DeleteVideoAsync(string videoUrl);
    }
}
