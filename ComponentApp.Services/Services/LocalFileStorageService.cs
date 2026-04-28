using ComponentApp.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _basePath;

        public LocalFileStorageService(IConfiguration configuration)
        {
            _basePath = configuration["FileStorage:BasePath"]
                ?? throw new InvalidOperationException("FileStorage:BasePath appsettings.json'da tanımlı değil.");
        }

        public async Task<string> UploadAsync(Stream stream, string originalFileName, int cihazId)
        {
            // {basePath}/{cihazId}/{guid}{ext}
            var ext = Path.GetExtension(originalFileName).ToLowerInvariant();
            var guid = Guid.NewGuid().ToString("N");
            var relativePath = Path.Combine(cihazId.ToString(), $"{guid}{ext}");
            var fullPath = Path.Combine(_basePath, relativePath);

            // Klasör yoksa oluştur
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            using var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
            await stream.CopyToAsync(fs);

            return relativePath;  // DB'ye bu kaydedilir
        }

        public Task<Stream> DownloadAsync(string storagePath)
        {
            var fullPath = Path.Combine(_basePath, storagePath);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException("Dosya bulunamadı.", fullPath);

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
    }
}
