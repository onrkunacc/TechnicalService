using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Services.Services
{
    public class CihazBelgeService : ICihazBelgeService
    {
        private readonly ComponentAppDbContext _context;
        private readonly IFileStorageService _storage;

        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx",
            ".png", ".jpg", ".jpeg", ".webp"
        };

        private const long MaxFileSizeBytes = 25L * 1024 * 1024; // 25 MB

        public CihazBelgeService(ComponentAppDbContext context, IFileStorageService storage)
        {
            _context = context;
            _storage = storage;
        }

        public async Task<List<CihazBelge>> GetByCihazIdAsync(int cihazId)
        {
            return await _context.CihazBelgeleri
                .AsNoTracking()
                .Include(b => b.YukleyenKullanici)
                .Where(b => b.CihazId == cihazId)
                .OrderByDescending(b => b.YuklemeTarihi)
                .ToListAsync();
        }

        public async Task<CihazBelge> UploadAsync(
            int cihazId, IFormFile file,
            string belgeTuru, string belgeAdi,
            int? yukleyenId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Dosya bos olamaz.");

            if (file.Length > MaxFileSizeBytes)
                throw new ArgumentException($"Dosya boyutu 25 MB'i asamaz.");

            var ext = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(ext))
                throw new ArgumentException($"Izin verilmeyen dosya turu: {ext}");

            if (string.IsNullOrWhiteSpace(belgeAdi))
                belgeAdi = Path.GetFileNameWithoutExtension(file.FileName);

            using var stream = file.OpenReadStream();
            var storagePath = await _storage.UploadAsync(stream, file.FileName, cihazId);

            var belge = new CihazBelge
            {
                CihazId = cihazId,
                BelgeAdi = belgeAdi.Trim(),
                BelgeTuru = belgeTuru,
                OrijinalDosyaAdi = file.FileName,
                DosyaUzantisi = ext.ToLowerInvariant(),
                MimeType = file.ContentType,
                BoyutByte = file.Length,
                StoragePath = storagePath,
                YukleyenKullaniciId = yukleyenId,
                YuklemeTarihi = DateTime.Now
            };

            _context.CihazBelgeleri.Add(belge);
            await _context.SaveChangesAsync();
            return belge;
        }

        public async Task<(Stream stream, string contentType, string fileName)> DownloadAsync(int belgeId)
        {
            var belge = await _context.CihazBelgeleri.FirstOrDefaultAsync(b => b.CihazBelgeId == belgeId);
            if (belge == null) throw new KeyNotFoundException("Belge bulunamadi.");

            var stream = await _storage.DownloadAsync(belge.StoragePath);
            return (stream, belge.MimeType, belge.OrijinalDosyaAdi);
        }

        public async Task<string> GetPreviewUrlAsync(int belgeId)
        {
            var belge = await _context.CihazBelgeleri.FirstOrDefaultAsync(b => b.CihazBelgeId == belgeId);
            if (belge == null) throw new KeyNotFoundException("Belge bulunamadi.");
            return _storage.GetWebUrl(belge.StoragePath);
        }

        public async Task SoftDeleteAsync(int belgeId)
        {
            var belge = await _context.CihazBelgeleri
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(b => b.CihazBelgeId == belgeId);
            if (belge == null) return;

            belge.IsDeleted = true;
            belge.SilinmeTarihi = DateTime.Now;
            await _context.SaveChangesAsync();
            await _storage.DeleteAsync(belge.StoragePath);
        }
    }
}
