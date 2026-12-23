// File: ComponentApp.Web/Controllers/CihazController.cs
using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Web.Controllers
{
    public class CihazController : Controller
    {
        private readonly ICihazService _cihazService;
        private readonly IHastaneService _hastaneService;
        private readonly IKullaniciService _kullaniciService;
        private readonly ICihazTanimiService _cihazTanimiService;
        private readonly ILogger<CihazController> _logger;
        private readonly ComponentAppDbContext _context;

        public CihazController(
            ICihazService cihazService,
            IHastaneService hastaneService,
            IKullaniciService kullaniciService,
            ICihazTanimiService cihazTanimiService,
            ILogger<CihazController> logger,
            ComponentAppDbContext context)
        {
            _cihazService = cihazService;
            _hastaneService = hastaneService;
            _kullaniciService = kullaniciService;
            _cihazTanimiService = cihazTanimiService;
            _logger = logger;
            _context = context;
        }

        // ── Index ─────────────────────────────────────────────────────────
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            try
            {
                var rows = await _cihazService.GetCihazIndexRowsAsync(ct);
                var viewModels = rows.Select(c => new CihazViewModel
                {
                    CihazId = c.CihazId,
                    CihazAdi = c.CihazAdi,
                    SeriNo = c.SeriNo,
                    Konum = c.Konum,
                    Durum = c.Durum,
                    HastaneId = c.HastaneId,
                    HastaneAdi = c.HastaneAdi,
                    AktifIslem = c.AktifIslem,
                    SorumluKullaniciId = c.SorumluKullaniciId,
                    SorumluAdi = c.SorumluAdi,
                    Employment = c.Employment,
                    ModuleType = c.ModuleType,
                    InstallDate = c.InstallDate,
                    ImportDate = c.ImportDate,
                    IsRefurb = c.IsRefurb,
                    City = c.City,
                    ProductionAgeYears = c.ProductionAgeYears,
                    ImportAgeYears = c.ImportAgeYears,
                    SonBakimTarihi = c.LastServiceDate,
                    Ownership = c.Ownership
                }).ToList();

                // ── YENİ: Şehir filtre listesi için ViewBag ──────────────────
                ViewBag.Sehirler = viewModels
                    .Where(c => !string.IsNullOrWhiteSpace(c.City))
                    .Select(c => c.City!.Trim())
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                return View(viewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz listesi yüklenirken hata oluştu.");
                TempData["Error"] = "Cihaz listesi yüklenemedi.";
                ViewBag.Sehirler = new List<string>();
                return View(new List<CihazViewModel>());
            }
        }

        // ── Dropdown yardımcıları ─────────────────────────────────────────
        private List<SelectListItem> GetKullaniciSelectList(int? selectedId = null)
        {
            var list = new List<SelectListItem>
            {
                new SelectListItem { Value = "", Text = "— Sorumlu seçilmedi —" }
            };
            list.AddRange(
                _kullaniciService.GetAllKullanicilar()
                    .OrderBy(k => k.Isim).ThenBy(k => k.Soyisim)
                    .Select(k => new SelectListItem
                    {
                        Value = k.KullaniciId.ToString(),
                        Text = $"{k.Isim} {k.Soyisim}",
                        Selected = selectedId.HasValue && k.KullaniciId == selectedId.Value
                    })
            );
            return list;
        }

        private List<SelectListItem> GetOwnershipSelectList(OwnershipDurumu? selected = null)
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "0", Text = "— Seçiniz —",  Selected = selected == OwnershipDurumu.Belirsiz || selected == null },
                new SelectListItem { Value = "1", Text = "🔑 Rent (Kiralık)", Selected = selected == OwnershipDurumu.Rent },
                new SelectListItem { Value = "2", Text = "✅ Sold (Satıldı)", Selected = selected == OwnershipDurumu.Sold }
            };
        }

        private List<SelectListItem> GetCihazAdiSelectList(string? selected = null)
        {
            var list = new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = "— Cihaz adı seçin —" }
                };

            var tanimlar = _cihazTanimiService.GetAll()
                .OrderBy(t => t.Ad)
                .ToList();

            if (!string.IsNullOrEmpty(selected) &&
                !tanimlar.Any(t => t.Ad.Equals(selected, StringComparison.OrdinalIgnoreCase)))
            {
                list.Add(new SelectListItem
                {
                    Value = selected,
                    Text = selected + " (mevcut)",
                    Selected = true
                });
            }

            list.AddRange(
                tanimlar.Select(t => new SelectListItem
                {
                    Value = t.Ad,
                    Text = t.Ad,
                    Selected = t.Ad.Equals(selected, StringComparison.OrdinalIgnoreCase)
                })
            );
            return list;
        }

        private List<SelectListItem> GetModulTipiSelectList(string? selected = null)
        {
            var list = new List<SelectListItem>
                {
                    new SelectListItem { Value = "", Text = "— Modül tipi seçin —" }
                };

            var tipler = _cihazTanimiService.GetAllModulTipleri()
                .OrderBy(t => t.Ad)
                .ToList();

            if (!string.IsNullOrEmpty(selected) &&
                !tipler.Any(t => t.Ad.Equals(selected, StringComparison.OrdinalIgnoreCase)))
            {
                list.Add(new SelectListItem
                {
                    Value = selected,
                    Text = selected + " (mevcut)",
                    Selected = true
                });
            }

            list.AddRange(
                tipler.Select(t => new SelectListItem
                {
                    Value = t.Ad,
                    Text = t.Ad,
                    Selected = t.Ad.Equals(selected, StringComparison.OrdinalIgnoreCase)
                })
            );
            return list;
        }

        // ── Create GET ────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult Create()
        {
            try
            {
                var model = new CihazViewModel
                {
                    Durum = "Aktif",
                    Hastaneler = _hastaneService.GetAllHastaneler()
                        .Select(h => new SelectListItem { Value = h.HastaneId.ToString(), Text = h.HastaneAdi })
                        .ToList(),
                    Kullanicilar = GetKullaniciSelectList(),
                    OwnershipList = GetOwnershipSelectList(),
                    CihazAdiList = GetCihazAdiSelectList(),
                    ModulTipiList = GetModulTipiSelectList()
                };
                return PartialView("_CreateCihazModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz ekleme formu yüklenirken hata oluştu.");
                return StatusCode(500, "Form yüklenemedi.");
            }
        }

        // ── Create POST ───────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CihazViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Lütfen gerekli alanları doldurunuz." });

            if (!string.IsNullOrWhiteSpace(model.SeriNo) &&
                _cihazService.SeriNoExists(model.SeriNo.Trim()))
            {
                return Json(new { success = false, message = $"'{model.SeriNo}' seri numaralı bir cihaz zaten kayıtlı!" });
            }

            try
            {
                var cihaz = new Cihaz
                {
                    CihazAdi = model.CihazAdi,
                    SeriNo = model.SeriNo?.Trim() ?? "",
                    HastaneId = model.HastaneId,
                    Konum = model.Konum,
                    Durum = string.IsNullOrWhiteSpace(model.Durum) ? "Aktif" : model.Durum,
                    SorumluKullaniciId = model.SorumluKullaniciId,
                    Employment = model.Employment,
                    ModuleType = model.ModuleType,
                    Ownership = model.Ownership,
                    InstallDate = model.InstallDate,
                    ManufactureDate = model.ManufactureDate,
                    ImportDate = model.ImportDate,
                    IsRefurb = model.IsRefurb,
                    City = model.City,
                    AktifIslem = "Kayıt",
                    KayitTarihi = DateTime.Now
                };
                _cihazService.AddCihaz(cihaz);
                return Json(new { success = true, message = "Cihaz başarıyla kaydedildi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz ekleme sırasında hata oluştu.");
                return Json(new { success = false, message = "Kayıt sırasında hata oluştu: " + ex.Message });
            }
        }

        // ── Edit GET ──────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult Edit(int id)
        {
            try
            {
                var cihaz = _cihazService.GetCihazById(id);
                if (cihaz == null) return NotFound();

                var model = new CihazViewModel
                {
                    CihazId = cihaz.CihazId,
                    CihazAdi = cihaz.CihazAdi,
                    SeriNo = cihaz.SeriNo,
                    Konum = cihaz.Konum,
                    Durum = cihaz.Durum,
                    HastaneId = cihaz.HastaneId,
                    AktifIslem = cihaz.AktifIslem,
                    SorumluKullaniciId = cihaz.SorumluKullaniciId,
                    SorumluAdi = cihaz.SorumluKullanici != null
                        ? $"{cihaz.SorumluKullanici.Isim} {cihaz.SorumluKullanici.Soyisim}" : null,
                    Employment = cihaz.Employment,
                    ModuleType = cihaz.ModuleType,
                    Ownership = cihaz.Ownership,
                    InstallDate = cihaz.InstallDate,
                    ManufactureDate = cihaz.ManufactureDate,
                    ImportDate = cihaz.ImportDate,
                    IsRefurb = cihaz.IsRefurb,
                    City = cihaz.City,
                    Hastaneler = _hastaneService.GetAllHastaneler()
                        .Select(h => new SelectListItem
                        {
                            Value = h.HastaneId.ToString(),
                            Text = h.HastaneAdi,
                            Selected = cihaz.HastaneId.HasValue && h.HastaneId == cihaz.HastaneId.Value
                        }).ToList(),
                    Kullanicilar = GetKullaniciSelectList(cihaz.SorumluKullaniciId),
                    OwnershipList = GetOwnershipSelectList(cihaz.Ownership),
                    CihazAdiList = GetCihazAdiSelectList(cihaz.CihazAdi),
                    ModulTipiList = GetModulTipiSelectList(cihaz.ModuleType)
                };
                return PartialView("_EditCihazModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz düzenleme formu yüklenemedi. Id: {Id}", id);
                return StatusCode(500, "Form yüklenemedi.");
            }
        }

        // ── Edit POST ─────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CihazViewModel model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Gerekli alanlar eksik." });

            if (!string.IsNullOrWhiteSpace(model.SeriNo) &&
                _cihazService.SeriNoExists(model.SeriNo.Trim(), model.CihazId))
            {
                return Json(new { success = false, message = $"'{model.SeriNo}' seri numaralı başka bir cihaz zaten kayıtlı!" });
            }

            try
            {
                var cihaz = _cihazService.GetCihazById(model.CihazId);
                if (cihaz == null)
                    return Json(new { success = false, message = "Cihaz bulunamadı." });

                cihaz.CihazAdi = model.CihazAdi;
                cihaz.SeriNo = model.SeriNo?.Trim() ?? "";
                cihaz.Konum = model.Konum;
                cihaz.Durum = model.Durum;
                cihaz.HastaneId = model.HastaneId;
                cihaz.SorumluKullaniciId = model.SorumluKullaniciId;
                cihaz.Employment = model.Employment;
                cihaz.ModuleType = model.ModuleType;
                cihaz.Ownership = model.Ownership;
                cihaz.InstallDate = model.InstallDate;
                cihaz.ManufactureDate = model.ManufactureDate;
                cihaz.ImportDate = model.ImportDate;
                cihaz.IsRefurb = model.IsRefurb;
                cihaz.City = model.City;
                cihaz.GuncellemeTarihi = DateTime.Now;
                cihaz.AktifIslem = "Bilgiler güncellendi";

                _cihazService.UpdateCihaz(cihaz);
                return Json(new { success = true, message = "Cihaz başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz güncellenirken hata oluştu. Id: {Id}", model.CihazId);
                return Json(new { success = false, message = "Güncelleme başarısız." });
            }
        }

        // ── Delete ────────────────────────────────────────────────────────
        private bool IsAdmin() =>
            string.Equals(HttpContext.Session.GetString("Rol"), "admin", StringComparison.OrdinalIgnoreCase);

        // Silmeden önce: cihaza bağlı kayıtların sayısını döner (admin onay penceresi için)
        [HttpGet]
        public async Task<IActionResult> SilmeOnizle(int id, CancellationToken ct)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "Cihaz silme yetkiniz yok." });

            var varMi = await _context.Cihazlar.AsNoTracking().AnyAsync(c => c.CihazId == id, ct);
            if (!varMi)
                return Json(new { success = false, message = "Cihaz bulunamadı." });

            var servis = await _context.Servisler.AsNoTracking().CountAsync(s => s.CihazId == id, ct);
            var istek = await _context.Istekler.AsNoTracking().CountAsync(i => i.CihazId == id, ct);
            var hareket = await _context.CihazHareketleri.AsNoTracking().CountAsync(h => h.CihazId == id, ct);
            var belge = await _context.CihazBelgeleri.AsNoTracking().CountAsync(b => b.CihazId == id, ct);

            return Json(new { success = true, servis, istek, hareket, belge, toplam = servis + istek + hareket + belge });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, bool onay = false, CancellationToken ct = default)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "Cihaz silme yetkiniz yok." });

            try
            {
                var cihazBilgi = await _context.Cihazlar.AsNoTracking()
                    .Where(c => c.CihazId == id)
                    .Select(c => new { c.CihazAdi, c.SeriNo })
                    .FirstOrDefaultAsync(ct);
                if (cihazBilgi == null)
                    return Json(new { success = false, message = "Cihaz bulunamadı." });

                var servisSayisi = await _context.Servisler.AsNoTracking().CountAsync(s => s.CihazId == id, ct);
                var istekSayisi = await _context.Istekler.AsNoTracking().CountAsync(i => i.CihazId == id, ct);
                var hareketSayisi = await _context.CihazHareketleri.AsNoTracking().CountAsync(h => h.CihazId == id, ct);
                var belgeSayisi = await _context.CihazBelgeleri.AsNoTracking().CountAsync(b => b.CihazId == id, ct);
                var toplam = servisSayisi + istekSayisi + hareketSayisi + belgeSayisi;

                // Bağlı kayıt varsa admin onayı olmadan silme
                if (toplam > 0 && !onay)
                    return Json(new { success = false, requiresConfirm = true, message = "Cihaz üzerinde kayıtlar var, onay gerekli." });

                await using var tx = await _context.Database.BeginTransactionAsync(ct);

                // Servis kayıtları KORUNUR: cihaz adı / seri no servis kaydına arşivlenir, sonra bağlantı kaldırılır
                if (servisSayisi > 0)
                {
                    var arsivAdi = cihazBilgi.CihazAdi;
                    var arsivSeri = cihazBilgi.SeriNo;
                    await _context.Servisler
                        .Where(s => s.CihazId == id)
                        .ExecuteUpdateAsync(set => set
                            .SetProperty(s => s.CihazAdiArsiv, arsivAdi)
                            .SetProperty(s => s.CihazSeriNoArsiv, arsivSeri)
                            .SetProperty(s => s.CihazId, (int?)null), ct);
                }

                // İstek / hareket / belge kayıtları veritabanında cascade ile silinir
                await _context.Cihazlar.Where(c => c.CihazId == id).ExecuteDeleteAsync(ct);

                await tx.CommitAsync(ct);

                _logger.LogWarning("Cihaz silindi. Id: {Id}, Servis: {S}, İstek: {I}, Hareket: {H}, Belge: {B}, Kullanıcı: {U}",
                    id, servisSayisi, istekSayisi, hareketSayisi, belgeSayisi, HttpContext.Session.GetString("KullaniciAdi"));

                return Json(new { success = true, message = "Cihaz silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz silinirken hata oluştu. Id: {Id}", id);
                return Json(new { success = false, message = "Cihaz silinemedi." });
            }
        }

        // ── Details ───────────────────────────────────────────────────────
        [HttpGet]
        public IActionResult Details(int id)
        {
            try
            {
                var cihaz = _cihazService.GetCihazById(id);
                if (cihaz == null) return NotFound();

                var model = new CihazViewModel
                {
                    CihazId = cihaz.CihazId,
                    CihazAdi = cihaz.CihazAdi,
                    SeriNo = cihaz.SeriNo,
                    Konum = cihaz.Konum,
                    Durum = cihaz.Durum,
                    HastaneId = cihaz.HastaneId,
                    HastaneAdi = cihaz.Hastane?.HastaneAdi ?? "Bilinmiyor",
                    SonBakimTarihi = cihaz.SonBakimTarihi,
                    AktifIslem = cihaz.AktifIslem,
                    SorumluKullaniciId = cihaz.SorumluKullaniciId,
                    SorumluAdi = cihaz.SorumluKullanici != null
                        ? $"{cihaz.SorumluKullanici.Isim} {cihaz.SorumluKullanici.Soyisim}" : null,
                    Employment = cihaz.Employment,
                    ModuleType = cihaz.ModuleType,
                    Ownership = cihaz.Ownership,
                    InstallDate = cihaz.InstallDate,
                    ManufactureDate = cihaz.ManufactureDate,
                    ImportDate = cihaz.ImportDate,
                    IsRefurb = cihaz.IsRefurb,
                    City = cihaz.City,
                    ProductionAgeYears = cihaz.ProductionAgeYears,
                    ImportAgeYears = cihaz.ImportAgeYears
                };
                return PartialView("_CihazDetailsModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz detayları yüklenirken hata oluştu. Id: {Id}", id);
                return StatusCode(500, "Detay yüklenemedi.");
            }
        }

        // ── YENİ: Cihaza ait servisleri getir (AJAX — Details modalindeki sekme için) ──
        [HttpGet]
        public IActionResult GetCihazServisleri(int cihazId)
        {
            try
            {
                var servisler = _cihazService.GetServislerByCihazId(cihazId);

                var acikServisler = servisler
                    .Where(s => s.KapanmaTarih == null)
                    .OrderByDescending(s => s.KayitTarihi)
                    .Select(s => new
                    {
                        id = s.Id,
                        formNo = s.FormNo,
                        durum = s.Durum?.Ad ?? "-",
                        cagriNedeni = s.CagriNedeni?.Ad ?? "-",
                        problem = s.ProblemAciklama?.Ad ?? "-",
                        personel = s.Personel != null ? $"{s.Personel.Isim} {s.Personel.Soyisim}" : "-",
                        kayitTarihi = s.KayitTarihi.HasValue ? s.KayitTarihi.Value.ToString("dd.MM.yyyy") : "-"
                    }).ToList();

                var kapaliServisler = servisler
                    .Where(s => s.KapanmaTarih != null)
                    .OrderByDescending(s => s.KapanmaTarih)
                    .Select(s => new
                    {
                        id = s.Id,
                        formNo = s.FormNo,
                        cagriNedeni = s.CagriNedeni?.Ad ?? "-",
                        problem = s.ProblemAciklama?.Ad ?? "-",
                        kapatan = s.Kapatan != null ? $"{s.Kapatan.Isim} {s.Kapatan.Soyisim}" : "-",
                        kapanmaTarihi = s.KapanmaTarih.HasValue ? s.KapanmaTarih.Value.ToString("dd.MM.yyyy") : "-"
                    }).ToList();

                return Json(new
                {
                    success = true,
                    acikSayisi = acikServisler.Count,
                    kapaliSayisi = kapaliServisler.Count,
                    acikServisler,
                    kapaliServisler
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz servisleri alınamadı. CihazId: {Id}", cihazId);
                return Json(new { success = false, message = "Servis geçmişi alınamadı." });
            }
        }

        // ── YENİ: Cihaz PDF raporu ──────────────────────────────────────
        [HttpGet]
        public IActionResult Pdf(int id)
        {
            var cihaz = _cihazService.GetCihazById(id);
            if (cihaz == null) return NotFound();

            var pdfBytes = _cihazService.GenerateCihazRaporu(id);
            var fileName = $"Cihaz_{cihaz.SeriNo}_{DateTime.Now:yyyyMMdd}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }

        // ── Seri No kontrol endpoint'i (AJAX) ────────────────────────────
        [HttpGet]
        public IActionResult SeriNoKontrol(string seriNo, int? cihazId = null)
        {
            if (string.IsNullOrWhiteSpace(seriNo))
                return Json(new { exists = false });
            var exists = _cihazService.SeriNoExists(seriNo.Trim(), cihazId);
            return Json(new { exists });
        }

        // ── YENİ: Listeden hızlı Aktif/Pasif değiştirme ──────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DurumDegistir(int id, string durum)
        {
            try
            {
                var istenen = (durum ?? "").Trim();
                var aktifMi = istenen.Equals("Aktif", StringComparison.OrdinalIgnoreCase);
                var pasifMi = istenen.Equals("Pasif", StringComparison.OrdinalIgnoreCase);
                if (!aktifMi && !pasifMi)
                    return Json(new { success = false, message = "Geçersiz durum değeri." });

                var cihaz = _cihazService.GetCihazById(id);
                if (cihaz == null)
                    return Json(new { success = false, message = "Cihaz bulunamadı." });

                var yeniDurum = aktifMi ? "Aktif" : "Pasif";
                cihaz.Durum = yeniDurum;
                cihaz.GuncellemeTarihi = DateTime.Now;
                cihaz.AktifIslem = "Durum değiştirildi";

                _cihazService.UpdateCihaz(cihaz);
                return Json(new { success = true, durum = yeniDurum, message = $"Cihaz {yeniDurum.ToLower()} yapıldı." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cihaz durumu değiştirilirken hata oluştu. Id: {Id}", id);
                return Json(new { success = false, message = "Durum değiştirilemedi." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetKonumlarByHastane(int hastaneId)
        {
            if (hastaneId <= 0) return Ok(Array.Empty<string>());

            var konumlar = await _context.Cihazlar
                .Where(c => c.HastaneId == hastaneId && !string.IsNullOrEmpty(c.Konum))
                .Select(c => c.Konum!.Trim())
                .Distinct()
                .OrderBy(k => k)
                .ToListAsync();

            return Ok(konumlar);
        }
    }
}