using ComponentApp.Data.Context;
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
    public  class ServisService : IServisService
    {
        private readonly ComponentAppDbContext _context;

        public ServisService(ComponentAppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Servis> GetAll()
        {
            return _context.Servisler
                .Include(s => s.Cihaz)
                .Include(s => s.Kurum)
                .Include(s => s.CagriNedeni)
                .Include(s => s.ProblemAciklama)
                .ToList();
        }

        public IEnumerable<Servis> GetActive() => _context.Servisler.Where(s => !s.KapandiMi).ToList();

        public IEnumerable<Servis> GetClosed() => _context.Servisler.Where(s => s.KapandiMi).ToList();

        public Servis? GetById(int id)
        {
            return _context.Servisler
                .Include(s => s.Cihaz)
                .Include(s => s.Kurum)
                .Include(s => s.Mudahaleler)
                .Include(s => s.YedekParcalar)
                .FirstOrDefault(s => s.Id == id);
        }

        public void Add(Servis servis)
        {
            servis.KayitTarihi = DateTime.Now;
            servis.KapandiMi = false;
            _context.Servisler.Add(servis);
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
            if (servis != null)
            {
                servis.KapandiMi = true;
                servis.KapanmaTarih = tarih ?? DateTime.Now;
                servis.KapatanId = kapatanId;
                _context.SaveChanges();
            }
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
                .Include(s => s.Mudahaleler)
                .Where(s => s.Mudahaleler.Any(m => m.PersonelId == kullaniciId))
                .ToList();
        }

        public IEnumerable<Servis> GetByDateRange(DateTime start, DateTime end)
        {
            return _context.Servisler
                .Where(s => s.KayitTarihi >= start && s.KayitTarihi <= end)
                .ToList();
        }

        public async Task<IEnumerable<Servis>> GetByHastaneIdAsync(int hastaneId)
        {
            return await _context.Servisler
                .Where(s => s.KurumId == hastaneId)
                .Include(s => s.Cihaz)
                .ToListAsync();
        }
    }
}
