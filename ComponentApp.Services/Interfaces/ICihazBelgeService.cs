using ComponentApp.Data.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface ICihazBelgeService
    {
        Task<List<CihazBelge>> GetByCihazIdAsync(int cihazId);
        Task<CihazBelge> UploadAsync(int cihazId, IFormFile file, string belgeTuru, string belgeAdi, int? yukleyenId);
        Task<(Stream stream, string contentType, string fileName)> DownloadAsync(int belgeId);
        Task<string> GetPreviewUrlAsync(int belgeId);
        Task SoftDeleteAsync(int belgeId);
    }
}

