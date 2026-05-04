using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace ComponentApp.Services.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _basePath;

        public LocalFileStorageService(IWebHostEnvironment env)
        {
            // wwwroot/uploads/cihaz-belgeleri
            _basePath = Path.Combine(env.WebRootPath, "uploads", "cihaz-belgeleri");
            Directory.CreateDirectory(_basePath);
        }

        public async Task<string> UploadAsync(Stream stream, string originalFileName, int cihazId)
        {
            var ext = Path.GetExtension(originalFileName).ToLowerInvariant();
            var guid = Guid.NewGuid().ToString("N");
            var relativePath = Path.Combine(cihazId.ToString(), $"{guid}{ext}");
            var fullPath = Path.Combine(_basePath, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            using var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
            await stream.CopyToAsync(fs);

            return relativePath;
        }

        public Task<Stream> DownloadAsync(string storagePath)
        {
            var fullPath = Path.Combine(_basePath, storagePath);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException("Dosya bulunamadi.", fullPath);

            Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
            return Task.FromResult(stream);
        }

        public Task DeleteAsync(string storagePath)
        {
            var fullPath = Path.Combine(_basePath, storagePath);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
            return Task.CompletedTask;
        }

        public string GetWebUrl(string storagePath)
        {
            return "/uploads/cihaz-belgeleri/" + storagePath.Replace("\\", "/");
        }
    }
}
