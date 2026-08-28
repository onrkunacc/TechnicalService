using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Services.Services
{
    public class ParcaHareketService : IParcaHareketService
    {
        private readonly ComponentAppDbContext _context;
        private readonly IParcaService _parcaService;   

        public ParcaHareketService(
            ComponentAppDbContext context,
            IParcaService parcaService)                  
        {
            _context = context;
            _parcaService = parcaService;                
        }

        public IEnumerable<ParcaHareket> GetByServisId(int servisId)
        {
            return _context.ParcaHareketleri
                .Include(p => p.Parca)
                .Where(p => p.ServisId == servisId)
                .ToList();
        }

        public void Add(ParcaHareket hareket)
        {
            // ── YENİ: Stok kontrolü — yoksa kullanıma izin verme ─────────
            if (!_parcaService.StokYeterliMi(hareket.ParcaId, hareket.Adet))
            {
                var mevcut = _parcaService.GetStokAdedi(hareket.ParcaId);
                var parca = _parcaService.GetParcaById(hareket.ParcaId);
                throw new InvalidOperationException(
                    $"'{parca?.ParcaTanimi ?? "Parça"}' için stokta yeterli miktar yok. " +
                    $"Mevcut stok: {mevcut}, İstenen: {hareket.Adet}. " +
                    $"Önce stok girişi yapılmalı.");
            }

            hareket.Tarih = DateTime.Now;
            _context.ParcaHareketleri.Add(hareket);
            _context.SaveChanges();

            // ── YENİ: Kullanılan miktarı stoktan düş ──────────────────────
            _parcaService.StoktanDus(hareket.ParcaId, hareket.Adet);
        }

        public void Delete(int id)
        {
            var entity = _context.ParcaHareketleri.Find(id);
            if (entity != null)
            {
                // ── YENİ: Silinince stoğu geri iade et ────────────────────
                _parcaService.StogaEkle(entity.ParcaId, entity.Adet);

                _context.ParcaHareketleri.Remove(entity);
                _context.SaveChanges();
            }
        }

        public int GetToplamAdetByParcaId(int parcaId)
        {
            return _context.ParcaHareketleri
                .Where(p => p.ParcaId == parcaId)
                .Sum(p => p.Adet);
        }
    }
}