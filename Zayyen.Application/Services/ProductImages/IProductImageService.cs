using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Application.Dto.Product.Request;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.ProductImages
 {
    public interface IProductImageService
     {
        Task <Result <List <ResponseProductImageDto >>> GetByProductAsync(int productId);
        Task <Result <ResponseProductImageDto >> AddAsync(string userId, int productId, RequestAddProductImageDto request, CancellationToken cancellationToken = default);
        Task <Result > SetMainAsync(string userId, int imageId);
        Task <Result > DeleteAsync(string userId, int imageId);
    }
}
