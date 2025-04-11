using ComponentApp.Data.Context;
using ComponentApp.Data.Interfaces;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class IstekService : IIstekService
    {
        private readonly IRepository<Istek> _istekRepository;
        private readonly ComponentAppDbContext _context;
        private readonly IRepository<GecmisIstek> _gecmisIstekRepository;

        public IstekService(IRepository<Istek> istekRepository,ComponentAppDbContext context, IRepository<GecmisIstek> gecmisIstekRepository)
        {
            _istekRepository = istekRepository;
            _context = context;
            _gecmisIstekRepository = gecmisIstekRepository;

        }

        public IQueryable<Istek> GetAllIstekler()
        {
            return _istekRepository.GetAll();
        }

        public Istek GetIstekById(int id)
        {
            return _context.Istekler
                   .Include(i => i.Parca)  // Parça ile ilişkili verileri de yükle
                   .Include(i => i.Hastane)
                   .Include(i => i.IsteyenKullanici)
                   .Include(i => i.Aksiyon)
                   .Include(i => i.Cihaz)  // Cihazla ilgili veriler için
                   .FirstOrDefault(i => i.IstekId == id);
        }

        public void AddIstek(Istek istek)
        {
            _context.Istekler.Add(istek);
            _context.SaveChanges();
           
        }

        public void UpdateIstek(Istek istek)
        {
            _istekRepository.Update(istek);

            // Eğer parça geldi olarak işaretlenmişse
            if (istek.GeldiMi == true)
            {
                // **Çift kaydı önlemek için önce kontrol yap!**
                var existingGecmisIstek = _gecmisIstekRepository.GetAll()
                    .FirstOrDefault(g => g.IstekId == istek.IstekId);

                if (existingGecmisIstek == null) // Eğer zaten varsa, yeniden ekleme
                {
                    var gecmisIstek = new GecmisIstek
                    {
                        IstekId = istek.IstekId,
                        ParcaNo = istek.Parca.ParcaNo,
                        ParcaTanimi = istek.Parca.ParcaTanimi,
                        Adet = istek.Adet,
                        HastaneAdi = istek.Hastane.HastaneAdi,
                        SeriNo = istek.Cihaz?.SeriNo ?? "Bilinmiyor",
                        IsteyenKullaniciAdi = istek.IsteyenKullanici.KullaniciAdi,
                        AksiyonTanimi = istek.Aksiyon.AksiyonTanimi,
                        KargoAdi = istek.KargoAdi,
                        FseStok = istek.FseStok,
                        CmsTicketNo = istek.CmsTicketNo,
                        TarihSaat = istek.TarihSaat ?? DateTime.Now,
                        Cost = istek.Cost,
                        GeldiMi = true,
                        GeldiTarih = DateTime.Now,
                        GeldiKullaniciAdi = "Kullanıcı Adı Buraya"
                    };

                    _gecmisIstekRepository.Add(gecmisIstek);
                }
            }

            _istekRepository.Save();
        }

        public void DeleteIstek(int id)
        {
            var istek = _istekRepository.GetById(id);
            if (istek != null)
            {
                _istekRepository.Delete(istek);
            }
        }
    }
}
