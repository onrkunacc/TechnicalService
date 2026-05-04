using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IFileStorageService
    {
        /// <summary>Dosyayı diske kaydeder, storage path döner.</summary>
        Task<string> UploadAsync(Stream stream, string originalFileName, int cihazId);

        /// <summary>Dosyayı stream olarak döner.</summary>
        Task<Stream> DownloadAsync(string storagePath);

        /// <summary>Dosyayı diskten siler.</summary>
        Task DeleteAsync(string storagePath);
        string GetWebUrl(string storagePath); 

    }
}
