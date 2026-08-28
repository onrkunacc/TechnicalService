using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.Models;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Runtime.Intrinsics.X86;

namespace ComponentApp.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IIstekService _istekService;
        private readonly IKullaniciService _kullaniciService;
        private readonly IGecmisIstekService _gecmisIstekService;
        private readonly ComponentAppDbContext _context;

        public HomeController(IIstekService istekService, IKullaniciService kullaniciService,IGecmisIstekService gecmisIstekService,ComponentAppDbContext context)
        {
            _istekService = istekService;
            _kullaniciService = kullaniciService;
            _gecmisIstekService = gecmisIstekService;
            _context = context;
        }


        public IActionResult Index()
        {
            try
            {
                var istekler = _istekService.GetAllIstekler()
                    .Include(i => i.Parca)
                    .Include(i => i.Aksiyon)
                    .Include(i => i.Hastane)
                    .Include(i => i.IsteyenKullanici)
                    .Include(i => i.Cihaz)
                    .Include(i => i.FseKullanici)
                    .Where(i => i.GeldiMi == false)
                    .OrderByDescending(i => i.TarihSaat)
                    .Select(i => new HomeIstekViewModel
                    {
                        IstekId = i.IstekId,
                        ParcaNo = i.Parca != null ? i.Parca.ParcaNo : "Bilinmiyor",
                        ParcaTanimi = i.Parca != null ? i.Parca.ParcaTanimi : "Bilinmiyor",
                        Adet = i.Adet,
                        HastaneAdi = i.Hastane != null ? i.Hastane.HastaneAdi : "Bilinmiyor",
                        SeriNo = i.Cihaz != null ? i.Cihaz.SeriNo : "Bilinmiyor",
                        IsteyenKullaniciAdi = i.IsteyenKullanici != null
                            ? $"{i.IsteyenKullanici.Isim} {i.IsteyenKullanici.Soyisim}"
                            : "Bilinmiyor",
                        AksiyonTanimi = i.Aksiyon != null ? i.Aksiyon.AksiyonTanimi : "Bilinmiyor",
                        FseKullaniciAdi = i.FseKullanici != null ? i.FseKullanici.AdSoyad : "—", // ✅ düzeltildi
                        CmsTicketNo = i.CmsTicketNo,
                        ParcaDurumu = i.ParcaDurumu,
                        Aciklama = i.Aciklama,
                        TarihSaat = i.TarihSaat.HasValue ? i.TarihSaat.Value.ToString("dd.MM.yyyy HH:mm") : "Belirtilmemiş",
                        Cost = i.Cost,
                        GeldiMi = i.GeldiMi
                    }).ToList();

                return View(istekler);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Index sayfasında hata: " + ex.Message);
                return RedirectToAction("Error", "Home");
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateParcaGeldi(int id, DateTime GeldiTarih, string GeldiSaat, string StokDurumu)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var istek = _istekService.GetAllIstekler()
                    .Include(x => x.Parca)
                    .Include(x => x.Hastane)
                    .Include(x => x.IsteyenKullanici)
                    .Include(x => x.Aksiyon)
                    .Include(x => x.Cihaz)
                    .Include(x => x.FseKullanici)
                    .FirstOrDefault(x => x.IstekId == id);

                if (istek == null)
                    return BadRequest("İstek bulunamadı.");

                if (string.IsNullOrWhiteSpace(StokDurumu))
                    return BadRequest("Stok durumu seçilmelidir.");

                var saatParca = TimeSpan.TryParse(GeldiSaat, out var saat) ? saat : TimeSpan.Zero;
                var tamZaman = GeldiTarih.Date + saatParca;

                var geldikullaniciAdi = HttpContext.Session.GetString("KullaniciAdi") ?? "Bilinmiyor";

                if (_gecmisIstekService.GetByIstekId(id) != null)
                    return BadRequest("Bu istek zaten geçmiş isteklere eklenmiş.");

                istek.GeldiMi = true;
                istek.TarihSaat = DateTime.Now;

                var fseId = istek.FseKullaniciId;
                var fseAd = fseId.HasValue
                    ? _context.FseKullanicilar.FirstOrDefault(x => x.Id == fseId)?.AdSoyad ?? "Bilinmiyor"
                    : "Bilinmiyor";

                _gecmisIstekService.AddGecmisIstek(new GecmisIstek
                {
                    IstekId = id,
                    ParcaNo = istek.Parca?.ParcaNo ?? "Bilinmiyor",
                    ParcaTanimi = istek.Parca?.ParcaTanimi ?? "Bilinmiyor",
                    Adet = istek.Adet,
                    HastaneAdi = istek.Hastane?.HastaneAdi ?? "Bilinmiyor",
                    SeriNo = istek.Cihaz?.SeriNo ?? "Bilinmiyor",
                    IsteyenKullaniciAdi = istek.IsteyenKullanici != null
                        ? $"{istek.IsteyenKullanici.Isim} {istek.IsteyenKullanici.Soyisim}" : "Bilinmiyor",
                    AksiyonTanimi = istek.Aksiyon?.AksiyonTanimi ?? "Bilinmiyor",
                    CmsTicketNo = istek.CmsTicketNo,
                    Cost = istek.Cost,
                    TarihSaat = istek.TarihSaat ?? DateTime.Now,
                    GeldiMi = true,
                    GeldiTarih = tamZaman,
                    GeldiKullaniciAdi = geldikullaniciAdi,
                    FseKullaniciId = fseId,
                    FseKullaniciAdi = fseAd
                });

                _istekService.UpdateIstek(istek);

                // ── DEĞİŞTİ: Stoğa ekleme artık HER ZAMAN otomatik yapılıyor ──────
                // (Önceden kullanıcıya "Stoğa Eklensin mi?" diye soruluyordu, artık
                // parça geldi işaretlenince koşulsuz stoğa ekleniyor.)
                if (istek.Parca != null)
                {
                    var mevcutStok = _context.Stok_Parcalar.FirstOrDefault(x => x.ParcaSeriNo == istek.Parca.ParcaNo);

                    if (mevcutStok != null)
                    {
                        mevcutStok.Adet += istek.Adet;
                        mevcutStok.StokDurumu = StokDurumu;
                    }
                    else
                    {
                        var yeniStok = new Stok_Parcalar
                        {
                            ParcaAdi = istek.Parca.ParcaTanimi,
                            ParcaSeriNo = istek.Parca.ParcaNo,
                            Adet = istek.Adet,
                            StokDurumu = StokDurumu
                        };
                        _context.Stok_Parcalar.Add(yeniStok);
                    }

                    _context.SaveChanges();
                }

                transaction.Commit();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine("Hata: " + ex.Message);
                return RedirectToAction("Error", "Home");
            }
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _istekService.DeleteIstek(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Console.WriteLine("İstek silme hatası: " + ex.Message);
                return RedirectToAction("Error");
            }
        }


        public IActionResult Error()
        {
            var error = HttpContext.Features.Get<IExceptionHandlerFeature>();
            if (error != null)
            {
                Console.WriteLine($"Hata Mesajı: {error.Error.Message}");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateParcaDurumu(int id, ParcaDurumu parcaDurumu)
        {
            try
            {
                var istek = _istekService.GetAllIstekler().FirstOrDefault(x => x.IstekId == id);
                if (istek == null)
                    return Json(new { success = false, message = "İstek bulunamadı." });

                istek.ParcaDurumu = parcaDurumu;
                _istekService.UpdateIstek(istek);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Parça durumu güncellenemedi: " + ex.Message });
            }
        }
    }
}
