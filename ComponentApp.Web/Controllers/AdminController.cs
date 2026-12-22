using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Web.Controllers
{
    [RoleCheck("admin")]
    public class AdminController : Controller
    {
        private readonly ComponentAppDbContext _context;

        private readonly ICihazTanimiService _cihazTanimiService;

        public AdminController(ComponentAppDbContext context,
            ICihazTanimiService cihazTanimiService)
        {
            _context = context;
            _cihazTanimiService = cihazTanimiService;
        }

        public IActionResult Index() => View();

        // ══════════════════════════════════════════════════════════════════
        // ÇAĞRI NEDENLERİ
        // ══════════════════════════════════════════════════════════════════
        [HttpGet]
        public async Task<IActionResult> CagriNedenleri()
        {
            var list = await _context.CagriNedenleri.AsNoTracking().OrderBy(x => x.Ad).ToListAsync();
            return View(list);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriNedeniEkle([FromForm] string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                return Json(new { success = false, message = "Ad boş olamaz." });
            if (await _context.CagriNedenleri.AnyAsync(x => x.Ad == ad.Trim()))
                return Json(new { success = false, message = "Bu isim zaten mevcut." });
            _context.CagriNedenleri.Add(new CagriNedeni { Ad = ad.Trim() });
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Eklendi." });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CagriNedeniSil([FromForm] int id)
        {
            var e = await _context.CagriNedenleri.FindAsync(id);
            if (e == null) return Json(new { success = false, message = "Bulunamadı." });
            _context.CagriNedenleri.Remove(e);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ══════════════════════════════════════════════════════════════════
        // DURUMLAR
        // ══════════════════════════════════════════════════════════════════
        [HttpGet]
        public async Task<IActionResult> Durumlar()
        {
            var list = await _context.Durumlar.AsNoTracking().OrderBy(x => x.Ad).ToListAsync();
            return View(list);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumEkle([FromForm] string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                return Json(new { success = false, message = "Ad boş olamaz." });
            if (await _context.Durumlar.AnyAsync(x => x.Ad == ad.Trim()))
                return Json(new { success = false, message = "Bu isim zaten mevcut." });
            _context.Durumlar.Add(new Durum { Ad = ad.Trim() });
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Eklendi." });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumSil([FromForm] int id)
        {
            var e = await _context.Durumlar.FindAsync(id);
            if (e == null) return Json(new { success = false, message = "Bulunamadı." });
            _context.Durumlar.Remove(e);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ══════════════════════════════════════════════════════════════════
        // PROBLEM AÇIKLAMALARI
        // ══════════════════════════════════════════════════════════════════
        [HttpGet]
        public async Task<IActionResult> ProblemAciklamalari()
        {
            var list = await _context.ProblemAciklamalari.AsNoTracking().OrderBy(x => x.Ad).ToListAsync();
            return View(list);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ProblemAciklamaEkle([FromForm] string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                return Json(new { success = false, message = "Ad boş olamaz." });
            if (await _context.ProblemAciklamalari.AnyAsync(x => x.Ad == ad.Trim()))
                return Json(new { success = false, message = "Bu isim zaten mevcut." });
            _context.ProblemAciklamalari.Add(new ProblemAciklama { Ad = ad.Trim() });
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Eklendi." });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ProblemAciklamaSil([FromForm] int id)
        {
            var e = await _context.ProblemAciklamalari.FindAsync(id);
            if (e == null) return Json(new { success = false, message = "Bulunamadı." });
            _context.ProblemAciklamalari.Remove(e);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ══════════════════════════════════════════════════════════════════
        // KULLANICILAR
        // ══════════════════════════════════════════════════════════════════
        [HttpGet]
        public IActionResult Kullanicilar() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> KullaniciEkle(
            [FromForm] string isim,
            [FromForm] string soyisim,
            [FromForm] string kullaniciAdi,
            [FromForm] string? email,
            [FromForm] string? sifre,
            [FromForm] int rolId,
            [FromForm] string? bolge)          // ← YENİ
        {
            if (string.IsNullOrWhiteSpace(isim) || string.IsNullOrWhiteSpace(soyisim))
                return Json(new { success = false, message = "İsim ve soyisim zorunludur." });
            if (string.IsNullOrWhiteSpace(kullaniciAdi))
                return Json(new { success = false, message = "Kullanıcı adı zorunludur." });
            if (await _context.Kullanicilar.AnyAsync(x => x.KullaniciAdi == kullaniciAdi.Trim()))
                return Json(new { success = false, message = "Bu kullanıcı adı zaten kullanılıyor." });
            if (rolId <= 0)
                return Json(new { success = false, message = "Rol seçiniz." });

            var kullanici = new Kullanicilar
            {
                KullaniciAdi = kullaniciAdi.Trim(),
                Isim = isim.Trim(),
                Soyisim = soyisim.Trim(),
                Email = email?.Trim() ?? "",
                Sifre = string.IsNullOrWhiteSpace(sifre) ? "" : sifre.Trim(),
                RolId = rolId,
                Bolge = bolge?.Trim()   // ← YENİ
            };

            _context.Kullanicilar.Add(kullanici);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Kullanıcı eklendi." });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> KullaniciSil([FromForm] int id)
        {
            var e = await _context.Kullanicilar.FindAsync(id);
            if (e == null) return Json(new { success = false, message = "Bulunamadı." });
            _context.Kullanicilar.Remove(e);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        // ── JSON GET endpoints ─────────────────────────────────────────────
        [HttpGet]
        public IActionResult GetRoller()
        {
            var tumRoller = _context.Set<Rol>()
                .AsNoTracking()
                .Select(r => new { id = r.RolId, ad = r.RolAdi ?? "" })
                .OrderBy(r => r.ad)
                .ToList();
            return Json(tumRoller);
        }

        [HttpGet]
        public async Task<IActionResult> GetCagriNedenleri()
        {
            var list = await _context.CagriNedenleri.AsNoTracking().OrderBy(x => x.Ad)
                .Select(x => new { id = x.Id, ad = x.Ad }).ToListAsync();
            return Json(list);
        }

        [HttpGet]
        public async Task<IActionResult> GetDurumlar()
        {
            var list = await _context.Durumlar.AsNoTracking().OrderBy(x => x.Ad)
                .Select(x => new { id = x.Id, ad = x.Ad }).ToListAsync();
            return Json(list);
        }

        [HttpGet]
        public async Task<IActionResult> GetProblemAciklamalari()
        {
            var list = await _context.ProblemAciklamalari.AsNoTracking().OrderBy(x => x.Ad)
                .Select(x => new { id = x.Id, ad = x.Ad }).ToListAsync();
            return Json(list);
        }

        [HttpGet]
        public async Task<IActionResult> GetKullanicilar()
        {
            var list = await _context.Kullanicilar
                .AsNoTracking()
                .Include(k => k.Rol)
                .OrderBy(k => k.Isim).ThenBy(k => k.Soyisim)
                .Select(k => new {
                    id = k.KullaniciId,
                    kullaniciAdi = k.KullaniciAdi,
                    adSoyad = (k.Isim ?? "") + " " + (k.Soyisim ?? ""),
                    email = k.Email,
                    rolId = k.RolId,
                    rolAdi = k.Rol != null ? k.Rol.RolAdi : "-",
                    bolge = k.Bolge ?? "",
                    aktif = k.Aktif
                })
                .ToListAsync();
            return Json(list);
        }

        // ── 2. YENİ: Aktif/Pasif değiştirme ────────────────────────────────────
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult KullaniciDurumDegistir([FromForm] int id, [FromForm] bool aktif)
        {
            var kullanici = _context.Kullanicilar.Find(id);
            if (kullanici == null)
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });

            kullanici.Aktif = aktif;
            _context.SaveChanges();

            return Json(new
            {
                success = true,
                message = aktif ? "Kullanıcı aktif edildi." : "Kullanıcı pasif edildi."
            });
        }
        // ════════════════════════════════════════════════════════════════════
        // CİHAZ TANIMLARI
        // ════════════════════════════════════════════════════════════════════

        [HttpGet]
        public IActionResult GetCihazTanimlari()
        {
            var list = _cihazTanimiService.GetAll()
                .Select(t => new { id = t.Id, ad = t.Ad });
            return Json(list);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CihazTanimiEkle([FromForm] string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                return Json(new { success = false, message = "Ad boş olamaz." });
            try
            {
                _cihazTanimiService.Add(ad);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CihazTanimiSil([FromForm] int id)
        {
            _cihazTanimiService.Delete(id);
            return Json(new { success = true });
        }

        // ════════════════════════════════════════════════════════════════════
        // MODÜL TİPLERİ
        // ════════════════════════════════════════════════════════════════════

        [HttpGet]
        public IActionResult GetModulTipleri()
        {
            var list = _cihazTanimiService.GetAllModulTipleri()
                .Select(t => new { id = t.Id, ad = t.Ad });
            return Json(list);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult ModulTipiEkle([FromForm] string ad)
        {
            if (string.IsNullOrWhiteSpace(ad))
                return Json(new { success = false, message = "Ad boş olamaz." });
            try
            {
                _cihazTanimiService.AddModulTipi(ad);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult ModulTipiSil([FromForm] int id)
        {
            _cihazTanimiService.DeleteModulTipi(id);
            return Json(new { success = true });
        }

    }
}

public class RolDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
}