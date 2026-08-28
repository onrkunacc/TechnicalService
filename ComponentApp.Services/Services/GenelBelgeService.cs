using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Services.Services
{
    public class GenelBelgeService : IGenelBelgeService
    {
        private readonly ComponentAppDbContext _context;
        private readonly IWebHostEnvironment _env;

        private const string KLASOR = "uploads/genel-belgeler";

        public GenelBelgeService(ComponentAppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private string GetFullFolderPath()
        {
            var path = Path.Combine(_env.WebRootPath, "uploads", "genel-belgeler");
            Directory.CreateDirectory(path);
            return path;
        }

        public async Task<List<GenelBelge>> GetAllAsync()
        {
            return await _context.GenelBelgeler
                .Include(b => b.YukleyenKullanici)
                .OrderByDescending(b => b.YuklemeTarihi)
                .ToListAsync();
        }

        public async Task<GenelBelge?> GetByIdAsync(int id)
        {
            return await _context.GenelBelgeler
                .Include(b => b.YukleyenKullanici)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<GenelBelge> UploadAsync(
            Stream fileStream, string orijinalDosyaAdi, string belgeAdi,
            DateTime? silinmeTarihi, string? aciklama, int? yukleyenKullaniciId)
        {
            var uzanti = Path.GetExtension(orijinalDosyaAdi);
            var dosyaAdi = $"{Guid.NewGuid()}{uzanti}";
            var tamYol = Path.Combine(GetFullFolderPath(), dosyaAdi);

            using (var fs = new FileStream(tamYol, FileMode.Create))
            {
                await fileStream.CopyToAsync(fs);
            }

            var boyut = new FileInfo(tamYol).Length;

            var belge = new GenelBelge
            {
                BelgeAdi = string.IsNullOrWhiteSpace(belgeAdi) ? orijinalDosyaAdi : belgeAdi.Trim(),
                DosyaAdi = dosyaAdi,
                OrijinalAd = orijinalDosyaAdi,
                Uzanti = uzanti.ToLowerInvariant(),
                BoyutBytes = boyut,
                YukleyenKullaniciId = yukleyenKullaniciId,
                YuklemeTarihi = DateTime.Now,
                SilinmeTarihi = silinmeTarihi,
                Aciklama = aciklama
            };

            _context.GenelBelgeler.Add(belge);
            await _context.SaveChangesAsync();
            return belge;
        }

        public async Task DeleteAsync(int id)
        {
            var belge = await _context.GenelBelgeler.FindAsync(id);
            if (belge == null) return;

            TryDeleteFile(belge.DosyaAdi);
            _context.GenelBelgeler.Remove(belge);
            await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteExpiredAsync()
        {
            var simdi = DateTime.Now;
            var suresiGecenler = await _context.GenelBelgeler
                .Where(b => b.SilinmeTarihi.HasValue && b.SilinmeTarihi.Value <= simdi)
                .ToListAsync();

            foreach (var b in suresiGecenler)
            {
                TryDeleteFile(b.DosyaAdi);
            }

            if (suresiGecenler.Any())
            {
                _context.GenelBelgeler.RemoveRange(suresiGecenler);
                await _context.SaveChangesAsync();
            }

            return suresiGecenler.Count;
        }

        private void TryDeleteFile(string dosyaAdi)
        {
            try
            {
                var tamYol = Path.Combine(GetFullFolderPath(), dosyaAdi);
                if (File.Exists(tamYol)) File.Delete(tamYol);
            }
            catch { /* dosya silinemese bile DB kaydı silinsin */ }
        }

        // ── Bildirim sayacı ──────────────────────────────────────────────

        public async Task<int> GetYeniSayisiAsync(int kullaniciId)
        {
            var okuma = await _context.GenelBelgeOkumalari
                .FirstOrDefaultAsync(o => o.KullaniciId == kullaniciId);

            // Hiç görüntülememişse — ilk girişte badge patlamasın diye şimdi kabul et
            if (okuma == null)
            {
                _context.GenelBelgeOkumalari.Add(new GenelBelgeOkuma
                {
                    KullaniciId = kullaniciId,
                    SonGorulmeTarihi = DateTime.Now
                });
                await _context.SaveChangesAsync();
                return 0;
            }

            return await _context.GenelBelgeler
                .CountAsync(b => b.YuklemeTarihi > okuma.SonGorulmeTarihi);
        }

        public async Task MarkGorunduAsync(int kullaniciId)
        {
            var okuma = await _context.GenelBelgeOkumalari
                .FirstOrDefaultAsync(o => o.KullaniciId == kullaniciId);

            if (okuma == null)
            {
                _context.GenelBelgeOkumalari.Add(new GenelBelgeOkuma
                {
                    KullaniciId = kullaniciId,
                    SonGorulmeTarihi = DateTime.Now
                });
            }
            else
            {
                okuma.SonGorulmeTarihi = DateTime.Now;
                _context.GenelBelgeOkumalari.Update(okuma);
            }
            await _context.SaveChangesAsync();
        }
    }
}