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
    public class YedekParcaService : IYedekParcaService
    {
        private readonly ComponentAppDbContext _context;

        public YedekParcaService(ComponentAppDbContext context)
        {
            _context = context;
        }


        public IEnumerable<YedekParca> GetAll()
        {
            return _context.YedekParcalar
                .Include(y => y.Parca)
                .Include(y => y.Servis)
                .ToList();
        }

        public YedekParca? GetById(int id)
        {
            return _context.YedekParcalar
                .Include(y => y.Parca)
                .Include(y => y.Servis)
                .FirstOrDefault(y => y.Id == id);
        }

        public void Add(YedekParca parca)
        {
            _context.YedekParcalar.Add(parca);
            _context.SaveChanges();
        }

        public void Update(YedekParca parca)
        {
            _context.YedekParcalar.Update(parca);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _context.YedekParcalar.Find(id);
            if (entity != null)
            {
                _context.YedekParcalar.Remove(entity);
                _context.SaveChanges();
            }
        }

        public IEnumerable<YedekParca> Search(string keyword)
        {
            return _context.YedekParcalar
                .Include(y => y.Parca)
                .Where(y => y.Parca.ParcaTanimi.Contains(keyword) || y.Parca.ParcaNo.Contains(keyword))
                .ToList();
        }

        public async Task AddRangeAsync(IEnumerable<YedekParca> items, CancellationToken cancellationToken = default)
        {
            // NİYE: Boş/NULL durumda gereksiz işlem ve DB çağrısını önlemek
            if (items == null) return;
            var list = items.Where(i => i is not null).ToList();
            if (list.Count == 0) return;

            // NİYE: Hepsi ya kaydedilsin ya da hiçbiri (tutarlılık)
            await using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await _context.YedekParcalar.AddRangeAsync(list, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken);
                throw; // NİYE: Üst katmana hata fırlatılarak log/uyarı akışı korunur
            }
        }
        public IEnumerable<YedekParca> GetByServisId(int servisId)
        {
            return _context.YedekParcalar
                .Where(x => x.ServisId == servisId)
                .ToList();
        }
    }
}
