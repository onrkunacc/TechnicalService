using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class CihazBelgeService : ICihazBelgeService
    {
        private readonly ComponentAppDbContext _context;
        private readonly IFileStorageService _storage;

        // İzin verilen uzantılar
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx"
        };

        // Max 25 MB
        private const long MaxFileSizeBytes = 25L * 1024 * 1024;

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
            int cihazId,
            IFormFile file,
            string belgeTuru,
            string belgeAdi,
            int? yukleyenId)
        {
            // ── Validasyon ───────────────────────────────────────────────
            if (file == null || file.Length == 0)
                throw new ArgumentException("Dosya boş olamaz.");

            if (file.Length > MaxFileSizeBytes)
                throw new ArgumentException($"Dosya boyutu 25 MB'ı aşamaz. Yüklenen: {file.Length / 1024 / 1024} MB");

            var ext = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(ext))
                throw new ArgumentException($"İzin verilmeyen dosya türü: {ext}. İzin verilenler: {string.Join(", ", AllowedExtensions)}");

            if (string.IsNullOrWhiteSpace(belgeAdi))
                belgeAdi = Path.GetFileNameWithoutExtension(file.FileName);

            // ── Dosyayı kaydet ───────────────────────────────────────────
            using var stream = file.OpenReadStream();
            var storagePath = await _storage.UploadAsync(stream, file.FileName, cihazId);

            // ── DB kaydı ─────────────────────────────────────────────────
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
            var belge = await _context.CihazBelgeleri
                .FirstOrDefaultAsync(b => b.CihazBelgeId == belgeId);

            if (belge == null)
                throw new KeyNotFoundException("Belge bulunamadı.");

            var stream = await _storage.DownloadAsync(belge.StoragePath);
            return (stream, belge.MimeType, belge.OrijinalDosyaAdi);
        }

        public async Task SoftDeleteAsync(int belgeId)
        {
            var belge = await _context.CihazBelgeleri
                .IgnoreQueryFilters()  // global filter bypass
                .FirstOrDefaultAsync(b => b.CihazBelgeId == belgeId);

            if (belge == null) return;

            belge.IsDeleted = true;
            belge.SilinmeTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            // Fiziksel dosyayı da sil
            await _storage.DeleteAsync(belge.StoragePath);
        }
    }
}
