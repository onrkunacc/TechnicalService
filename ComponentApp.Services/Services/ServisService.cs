using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Services.Services
{
    public class ServisService : IServisService
    {
        private readonly ComponentAppDbContext _context;

        public ServisService(ComponentAppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Servis> GetAll()
        {
            return _context.Servisler
                .AsNoTracking()
                .Include(s => s.Kurum)
                .Include(s => s.Cihaz)
                .Include(s => s.Durum)
                .Include(s => s.CagriNedeni)
                .Include(s => s.ProblemAciklama)
                .Include(s => s.Personel)      // ✅ listede personel adı için
                .Include(s => s.Kapatan)       // ✅ kapalı listede kapatan için
                .ToList();
        }

        public IEnumerable<Servis> GetActive()
        {
            return _context.Servisler
                .AsNoTracking()
                .Include(s => s.Kurum)
                .Include(s => s.Cihaz)
                .Include(s => s.Durum)
                .Include(s => s.CagriNedeni)     
                .Include(s => s.ProblemAciklama) 
                .Include(s => s.Personel)         
                .Include(s => s.KaydiYapan)
                .Where(s => !s.KapandiMi)
                .OrderByDescending(s => s.KayitTarihi)
                .ToList();
        }

        public IEnumerable<Servis> GetClosed()
        {
            return _context.Servisler
                .Include(s => s.Kurum)
                .Include(s => s.Cihaz)
                .Include(s => s.Durum)
                .Include(s => s.CagriNedeni)
                .Include(s => s.ProblemAciklama)
                .Include(s => s.Personel)
                .Include(s => s.KaydiYapan)   
                .Include(s => s.Kapatan)      
                .Where(s => s.KapandiMi)
                .OrderByDescending(s => s.KapanmaTarih)
                .ToList();
        }


        public Servis? GetById(int id)
        {
            return _context.Servisler
                .Include(s => s.Kurum)
                .Include(s => s.Cihaz)
                .Include(s => s.Durum)
                .Include(s => s.CagriNedeni)
                .Include(s => s.ProblemAciklama)
                .Include(s => s.Personel)
                .Include(s => s.Kapatan)
                .Include(s => s.KaydiYapan)
                .Include(s => s.Mudahaleler)
                    .ThenInclude(m => m.Personel)
                .Include(s => s.Mudahaleler)
                    .ThenInclude(m => m.Tip)
                .Include(s => s.ParcaHareketleri)
                    .ThenInclude(p => p.Parca)          // ← YENİ: parça adı/no için
                .Include(s => s.ParcaHareketleri)
                    .ThenInclude(p => p.Kullanici)      // ← YENİ: kullanan kişi için
                .FirstOrDefault(s => s.Id == id);
        }

        public void Add(Servis servis)
        {
            servis.KayitTarihi = servis.KayitTarihi ?? DateTime.Now;
            servis.AcmaTarihi = servis.AcmaTarihi ?? DateTime.Now;   
            servis.KapandiMi = false;

            servis.Islem = string.IsNullOrWhiteSpace(servis.Islem) ? "Açıldı" : servis.Islem;
            servis.IslemTarih = servis.IslemTarih ?? DateTime.Now;

            _context.Servisler.Add(servis);
            _context.SaveChanges();

            // FormNo üretimi
            servis.FormNo = $"OZEM-{servis.KayitTarihi:yyyyMMdd}-S{servis.Id:D6}";
            _context.SaveChanges();
        }

        public void Update(Servis servis)
        {
            _context.Servisler.Update(servis);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var servis = _context.Servisler.Find(id);
            if (servis != null)
            {
                _context.Servisler.Remove(servis);
                _context.SaveChanges();
            }
        }

        public void CloseServis(int id, int kapatanId, DateTime? tarih)
        {
            var servis = _context.Servisler.Find(id);
            if (servis == null) return;

            if (kapatanId <= 0)
                throw new InvalidOperationException("Kapatan kullanıcı belirlenemedi.");

            servis.KapandiMi = true;
            servis.KapanmaTarih = tarih ?? DateTime.Now;
            servis.KapatanId = kapatanId;

            servis.Islem = "Kapandı";
            servis.IslemTarih = DateTime.Now;

            _context.SaveChanges();
        }

        public void UpdateDurum(int servisId, string durumAdi)
        {
            var servis = _context.Servisler.Include(s => s.Durum).FirstOrDefault(s => s.Id == servisId);
            if (servis != null)
            {
                var yeniDurum = _context.Durumlar.FirstOrDefault(d => d.Ad == durumAdi);
                if (yeniDurum != null)
                {
                    servis.Durum = yeniDurum;
                    _context.SaveChanges();
                }
            }
        }

        public IEnumerable<Servis> GetByPersonel(int kullaniciId)
        {
            return _context.Servisler
                .AsNoTracking()
                .Include(s => s.Mudahaleler)
                .Where(s => s.Mudahaleler.Any(m => m.PersonelId == kullaniciId))
                .ToList();
        }

        public IEnumerable<Servis> GetByDateRange(DateTime start, DateTime end)
        {
            return _context.Servisler
                .AsNoTracking()
                .Where(s => s.KayitTarihi >= start && s.KayitTarihi <= end)
                .ToList();
        }

        public async Task<IEnumerable<Servis>> GetByHastaneIdAsync(int hastaneId)
        {
            return await _context.Servisler
                .AsNoTracking()
                .Where(s => s.KurumId == hastaneId)
                .Include(s => s.Cihaz)
                .Include(s => s.Kurum)
                .ToListAsync();
        }

    }
}
