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
    public class YardimciBirimServisService : IYardimciBirimServisService
    {
        private readonly ComponentAppDbContext _context;

        public YardimciBirimServisService(ComponentAppDbContext context)
        {
            _context = context;
        }

        public IQueryable<YardimciBirimServis> GetActive()
        {
            return _context.Set<YardimciBirimServis>()
                .AsNoTracking()
                .Include(x => x.Kurum)
                .Include(x => x.YardimciBirim)
                .Include(x => x.Durum)
                .Include(x => x.Personel)
                .Include(x => x.KaydiYapan)
                .Where(x => !x.KapandiMi)
                .OrderByDescending(x => x.KayitTarihi);
        }

        public IQueryable<YardimciBirimServis> GetClosed()
        {
            return _context.Set<YardimciBirimServis>()
                .AsNoTracking()
                .Include(x => x.Kurum)
                .Include(x => x.YardimciBirim)
                .Include(x => x.Durum)
                .Include(x => x.Personel)
                .Include(x => x.KaydiYapan)
                .Where(x => x.KapandiMi)
                .OrderByDescending(x => x.KapanmaTarih);
        }

        public YardimciBirimServis? GetById(int id)
        {
            return _context.Set<YardimciBirimServis>()
                .Include(x => x.Kurum)
                .Include(x => x.YardimciBirim)
                .Include(x => x.Durum)
                .Include(x => x.CagriNedeni)
                .Include(x => x.Personel)
                .Include(x => x.KaydiYapan)
                .Include(x => x.Kapatan)
                .FirstOrDefault(x => x.Id == id);
        }

        public void Add(YardimciBirimServis servis)
        {
            _context.Set<YardimciBirimServis>().Add(servis);
            _context.SaveChanges();
        }

        public void Update(YardimciBirimServis servis)
        {
            servis.DuzenlemeTarih = DateTime.Now;
            _context.Set<YardimciBirimServis>().Update(servis);
            _context.SaveChanges();
        }

        public void Close(int id, int kapatanId, DateTime kapanmaTarih)
        {
            var s = _context.Set<YardimciBirimServis>().FirstOrDefault(x => x.Id == id);
            if (s == null) return;

            s.KapandiMi = true;
            s.KapatanId = kapatanId;
            s.KapanmaTarih = kapanmaTarih;
            s.IslemTarih = kapanmaTarih;
            s.Islem = "Kapandı";

            _context.SaveChanges();
        }

        public async Task<string> GenerateNextFormNoAsync(int year, CancellationToken ct = default)
        {
           
            var prefix = $"YB-{year}-";

            
            var last = await _context.Set<YardimciBirimServis>()
                .AsNoTracking()
                .Where(x => x.FormNo != null && x.FormNo.StartsWith(prefix))
                .MaxAsync(x => x.FormNo, ct);

            var nextSeq = 1;
            if (!string.IsNullOrWhiteSpace(last) && last!.Length >= prefix.Length + 4)
            {
                var tail = last.Substring(prefix.Length);
                if (int.TryParse(tail, out var n)) nextSeq = n + 1;
            }

            return $"{prefix}{nextSeq:0000}";
        }
    }
}
