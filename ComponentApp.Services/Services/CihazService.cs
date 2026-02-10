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
    public class CihazService :ICihazService
    {
        private readonly IRepository<Cihaz> _cihazRepository;
        private readonly ComponentAppDbContext _context;
        

        public CihazService(IRepository<Cihaz> cihazRepository,ComponentAppDbContext context)
        {
            _cihazRepository = cihazRepository;
            _context = context; 
        }

        public IEnumerable<Cihaz> GetAllCihazlar()
        {
            return _cihazRepository.GetAll().Include(c => c.Hastane);
        }

        public Cihaz GetCihazById(int id)
        {
            return _context.Cihazlar
                .Include(c => c.Hastane) 
                .FirstOrDefault(c => c.CihazId == id);
        }

        public void AddCihaz(Cihaz cihaz)
        {
            _cihazRepository.Add(cihaz);
        }

        public void UpdateCihaz(Cihaz cihaz)
        {
            _cihazRepository.Update(cihaz);
        }

        public void DeleteCihaz(int id)
        {
            var cihaz = _cihazRepository.GetById(id);
            if (cihaz != null)
            {
                _cihazRepository.Delete(cihaz);
            }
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

        public Task<List<CihazIndexRow>> GetCihazIndexRowsAsync(CancellationToken ct = default)
        {
            return _context.Cihazlar
                .AsNoTracking()
                .Select(c => new CihazIndexRow
                {
                    CihazId = c.CihazId,
                    CihazAdi = c.CihazAdi,
                    SeriNo = c.SeriNo,
                    Konum = c.Konum,
                    Durum = c.Durum,
                    HastaneId = c.HastaneId,
                    HastaneAdi = c.Hastane != null ? c.Hastane.HastaneAdi : "Bilinmiyor",

                    Employment = c.Employment,
                    ModuleType = c.ModuleType,
                    InstallDate = c.InstallDate,
                    ImportDate = c.ImportDate,
                    IsRefurb = c.IsRefurb,
                    City = c.City,

                    ProductionAgeYears = c.ProductionAgeYears,
                    ImportAgeYears = c.ImportAgeYears,
                    AktifIslem = c.AktifIslem,

                    // ✅ Son Bakım: Servis tarihleri içinde en güncel olan
                    LastServiceDate = _context.Servisler
                        .AsNoTracking()
                        .Where(s => s.CihazId == c.CihazId)
                        .Select(s => s.KapanmaTarih
                                     ?? s.CozumTarihi
                                     ?? s.IslemTarih
                                     ?? s.DuzenlemeTarih
                                     ?? s.KayitTarihi)
                        .Max()
                })
                .ToListAsync(ct);
        }
    }
}
