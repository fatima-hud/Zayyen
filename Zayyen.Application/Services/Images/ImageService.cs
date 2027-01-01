
using Zayyen.Core.Results;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Zayyen.Application.Services.Images
{
    public class ImageService : IImageService
    {
        private readonly string _wwwroot;
        private readonly string _uploadFolder;

        public ImageService(IWebHostEnvironment webHostEnvironment)
        {
            _wwwroot = webHostEnvironment.WebRootPath
                ?? Path.Combine(
                    webHostEnvironment.ContentRootPath,
                    "wwwroot");

            _uploadFolder = Path.Combine(_wwwroot, "uploads");

            Directory.CreateDirectory(_uploadFolder);
        }

        public async Task<Result<string>> UploadImageAsync(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return Result<string>.BadRequest(
                    "لم يتم اختيار صورة");

            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".gif", ".webp"
            };

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return Result<string>.BadRequest(
                    "صيغة الصورة غير مسموحة");

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(_uploadFolder, fileName);

            try
            {
                await using var stream = new FileStream(
                    filePath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    81920,
                    useAsync: true);

                await file.CopyToAsync(stream, cancellationToken);

                var imageUrl = $"/uploads/{fileName}";

                return Result<string>.Success(imageUrl);
            }
            catch
            {
                // حذف الملف الجزئي إذا فشلت عملية الرفع
                if (File.Exists(filePath))
                    File.Delete(filePath);

                throw;
            }
        }

        public Task<Result> DeleteImageAsync(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return Task.FromResult(
                    Result.BadRequest("رابط الصورة غير صالح"));

            var fileName = Path.GetFileName(imageUrl);

            if (string.IsNullOrWhiteSpace(fileName))
                return Task.FromResult(
                    Result.BadRequest("رابط الصورة غير صالح"));

            var imagePath = Path.Combine(
                _uploadFolder,
                fileName);

            if (!File.Exists(imagePath))
                return Task.FromResult(
                    Result.NotFound("الصورة غير موجودة"));

            try
            {
                File.Delete(imagePath);

                return Task.FromResult(
                    Result.Success("تم حذف الصورة"));
            }
            catch
            {
                return Task.FromResult(
                    Result.Failure("تعذر حذف الصورة"));
            }
        }
    }
}
