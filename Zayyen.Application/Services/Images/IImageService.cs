using Zayyen.Core.Results;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Services.Images
 {
    public interface IImageService
     {
        public Task <Result <string >> UploadImageAsync(IFormFile file,CancellationToken cancellationToken);
        Task <Result > DeleteImageAsync(string imageUrl);
    }
}
