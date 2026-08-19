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
    public class CihazService : ICihazService
    {
        private readonly IRepository<Cihaz> _cihazRepository;
        private readonly ComponentAppDbContext _context;

        public CihazService(IRepository<Cihaz> cihazRepository, ComponentAppDbContext context)
        {
            _cihazRepository = cihazRepository;
            _context = context;
        }

        public IEnumerable<Cihaz> GetAllCihazlar()
        {
            return _cihazRepository.GetAll()
                .Include(c => c.Hastane)
                .Include(c => c.SorumluKullanici);   // ← YENİ
        }

        public Cihaz GetCihazById(int id)
        {
            return _context.Cihazlar
                .Include(c => c.Hastane)
                .Include(c => c.SorumluKullanici)    // ← YENİ
                .FirstOrDefault(c => c.CihazId == id);
        }

        public void AddCihaz(Cihaz cihaz) => _cihazRepository.Add(cihaz);
        public void UpdateCihaz(Cihaz cihaz) => _cihazRepository.Update(cihaz);

        public void DeleteCihaz(int id)
        {
            var cihaz = _cihazRepository.GetById(id);
            if (cihaz != null) _cihazRepository.Delete(cihaz);
        }

        public IEnumerable<(int Id, string Text)> GetCihazSelectItemsByHastane(int hastaneId)
        {
            return _context.Cihazlar
                .AsNoTracking()
                .Where(c => c.HastaneId == hastaneId)
                .OrderBy(c => c.CihazAdi)
                .Select(c => new ValueTuple<int, string>(
                    c.CihazId,
                    $"{(c.CihazAdi ?? "Cihaz")} - {(c.SeriNo ?? "Seri No Yok")}"
                ))
                .ToList();
        }

        public async Task<List<CihazIndexRow>> GetCihazIndexRowsAsync(CancellationToken ct = default)
        {
            // 1) Tüm cihazları tek sorguda çek (N+1 yok)
            var cihazlar = await _context.Cihazlar
                .AsNoTracking()
                .Include(c => c.Hastane)
                .Include(c => c.SorumluKullanici)
                .ToListAsync(ct);

            // 2) Son servis tarihlerini tek sorguda grup bazlı çek
            var sonServisler = await _context.Servisler
                .AsNoTracking()
                .GroupBy(s => s.CihazId)
                .Select(g => new
                {
                    CihazId = g.Key,
                    LastDate = g.Max(s => s.KapanmaTarih
                                         ?? s.CozumTarihi
                                         ?? s.IslemTarih
                                         ?? s.DuzenlemeTarih
                                         ?? s.KayitTarihi)
                })
                .ToDictionaryAsync(x => x.CihazId ?? 0, x => x.LastDate, ct);

            // 3) Bellekte birleştir
            return cihazlar.Select(c => new CihazIndexRow
            {
                CihazId = c.CihazId,
                CihazAdi = c.CihazAdi,
                SeriNo = c.SeriNo,
                Konum = c.Konum,
                Durum = c.Durum,
                HastaneId = c.HastaneId,
                HastaneAdi = c.Hastane?.HastaneAdi ?? "Bilinmiyor",

                SorumluKullaniciId = c.SorumluKullaniciId,
                SorumluAdi = c.SorumluKullanici != null
                    ? $"{c.SorumluKullanici.Isim} {c.SorumluKullanici.Soyisim}"
                    : null,

                Employment = c.Employment,
                ModuleType = c.ModuleType,
                InstallDate = c.InstallDate,
                ImportDate = c.ImportDate,
                IsRefurb = c.IsRefurb,
                City = c.City,
                ProductionAgeYears = c.ProductionAgeYears,
                ImportAgeYears = c.ImportAgeYears,
                AktifIslem = c.AktifIslem,
                Ownership = c.Ownership,

                LastServiceDate = sonServisler.TryGetValue(c.CihazId, out var d) ? d : null
            }).ToList();
        }

        public bool SeriNoExists(string seriNo, int? excludeId = null)
        {
            var q = _context.Cihazlar.Where(c => c.SeriNo == seriNo);
            if (excludeId.HasValue)
                q = q.Where(c => c.CihazId != excludeId.Value);
            return q.Any();
        }
    }
}
