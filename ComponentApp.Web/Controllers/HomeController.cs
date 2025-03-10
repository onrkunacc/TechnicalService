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
        
        // Anasayfa => false olan istekler görünecek.
        public IActionResult Index()
        {
            try
            {
                var istekler = _istekService.GetAllIstekler()
                    .Include(i => i.Parca)
                    .Include(i => i.Aksiyon)
                    .Include(i => i.Hastane)
                    .Include(i => i.IsteyenKullanici)
                    .Where(i => i.GeldiMi == false)
                    .Select(i => new HomeIstekViewModel
                    {
                        IstekId = i.IstekId,
                        ParcaNo = i.Parca != null ? i.Parca.ParcaNo : "Bilinmiyor",
                        ParcaTanimi = i.Parca != null ? i.Parca.ParcaTanimi : "Bilinmiyor",
                        Adet = i.Adet,
                        HastaneAdi = i.Hastane != null ? i.Hastane.HastaneAdi : "Bilinmiyor",
                        SeriNo = i.Parca != null && i.Parca.Cihaz != null ? i.Parca.Cihaz.SeriNo : "Bilinmiyor",
                        IsteyenKullaniciAdi = i.IsteyenKullanici != null ? i.IsteyenKullanici.KullaniciAdi : "Bilinmiyor",
                        AksiyonTanimi = i.Aksiyon != null ? i.Aksiyon.AksiyonTanimi : "Bilinmiyor",
                        KargoAdi = i.KargoAdi,
                        FseStok = i.FseStok,
                        CmsTicketNo = i.CmsTicketNo,
                        TarihSaat = i.TarihSaat.HasValue ? i.TarihSaat.Value.ToString("dd.MM.yyyy HH:mm") : "Belirtilmemiþ",
                        Cost = i.Cost,
                        GeldiMi = i.GeldiMi
                    }).ToList();

                return View(istekler);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Index sayfasýnda hata: " + ex.Message);
                return RedirectToAction("Error", "Home");
            }

        }
        [HttpPost]
        public IActionResult UpdateParcaGeldi(int id, string GeldiKullaniciAdi, DateTime GeldiTarih)
        {
            using (var transaction = _context.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
            {
                try
                {
                    var istek = _istekService.GetIstekById(id);
                    if (istek == null)
                    {
                        return BadRequest("Ýstek bulunamadý.");
                    }

                    if (istek.Parca == null || istek.Hastane == null || istek.Aksiyon == null || istek.IsteyenKullanici == null)
                    {
                        return BadRequest("Eksik iliþkili veriler var.");
                    }

                    // **Bu istek zaten geçmiþ isteklere eklenmiþ mi?**
                    var existingGecmisIstek = _gecmisIstekService.GetByIstekId(istek.IstekId);
                    if (existingGecmisIstek != null)
                    {
                        return BadRequest("Bu istek zaten geçmiþ isteklere eklenmiþ.");
                    }

                    // Güncelleme iþlemi
                    istek.GeldiMi = true;
                    istek.TarihSaat = DateTime.Now;

                    // Yeni geçmiþ istek oluþtur ve ekle
                    var gecmisIstek = new GecmisIstek
                    {
                        IstekId = istek.IstekId,
                        ParcaNo = istek.Parca.ParcaNo,
                        ParcaTanimi = istek.Parca.ParcaTanimi,
                        Adet = istek.Adet,
                        HastaneAdi = istek.Hastane.HastaneAdi,
                        SeriNo = istek.Parca.Cihaz?.SeriNo ?? "Bilinmiyor",
                        IsteyenKullaniciAdi = istek.IsteyenKullanici.KullaniciAdi,
                        AksiyonTanimi = istek.Aksiyon.AksiyonTanimi,
                        KargoAdi = istek.KargoAdi,
                        FseStok = istek.FseStok,
                        CmsTicketNo = istek.CmsTicketNo,
                        TarihSaat = istek.TarihSaat ?? DateTime.Now,
                        Cost = istek.Cost,
                        GeldiMi = true,
                        GeldiTarih = GeldiTarih,
                        GeldiKullaniciAdi = GeldiKullaniciAdi
                    };

                    _gecmisIstekService.AddGecmisIstek(gecmisIstek);
                    _istekService.UpdateIstek(istek);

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
        }

        public IActionResult Error()
        {
            var error = HttpContext.Features.Get<IExceptionHandlerFeature>();
            if (error != null)
            {
                Console.WriteLine($"Hata Mesajý: {error.Error.Message}");
            }
            return View();
        }
    }
}
