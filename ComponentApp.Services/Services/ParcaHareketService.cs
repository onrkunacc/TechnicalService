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
    public class ParcaHareketService : IParcaHareketService
    {
        private readonly ComponentAppDbContext _context;

        public ParcaHareketService(ComponentAppDbContext context)
        {
            _context = context;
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
            hareket.Tarih = DateTime.Now;
            _context.ParcaHareketleri.Add(hareket);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.ParcaHareketleri.Find(id);
            if (entity != null)
            {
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
