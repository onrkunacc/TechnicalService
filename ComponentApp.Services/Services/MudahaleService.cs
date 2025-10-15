using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class MudahaleService : IMudahaleService
    {
        private readonly ComponentAppDbContext _context;
        private readonly ILogger<MudahaleService> _logger;

        public MudahaleService(ComponentAppDbContext context, ILogger<MudahaleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        //   Tüm müdahaleleri getir
        public IEnumerable<ServisMudahale> GetAll()
        {
            try
            {
                return _context.ServisMudahaleleri
                    .Include(m => m.Personel)
                    .Include(m => m.Tip)
                    .Include(m => m.Servis)
                    .AsNoTracking()
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Tüm müdahaleler getirilirken hata oluştu.");
                return Enumerable.Empty<ServisMudahale>();
            }
        }

        //   Servise ait tüm müdahaleleri getir
        public IEnumerable<ServisMudahale> GetByServisId(int servisId)
        {
            try
            {
                return _context.ServisMudahaleleri
                    .Include(m => m.Personel)
                    .Include(m => m.Tip)
                    .Where(m => m.ServisId == servisId)
                    .OrderByDescending(m => m.Baslangic)
                    .AsNoTracking()
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Servise ait müdahaleler getirilirken hata oluştu. ServisId: {servisId}");
                return Enumerable.Empty<ServisMudahale>();
            }
        }

        //   Tek bir müdahaleyi getir
        public ServisMudahale? GetById(int id)
        {
            try
            {
                return _context.ServisMudahaleleri
                    .Include(m => m.Personel)
                    .Include(m => m.Tip)
                    .Include(m => m.Servis)
                    .FirstOrDefault(m => m.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Müdahale getirilemedi. Id: {id}");
                return null;
            }
        }

        //   Personel bazında müdahaleleri getir
        public IEnumerable<ServisMudahale> GetByPersonel(int personelId)
        {
            try
            {
                return _context.ServisMudahaleleri
                    .Include(m => m.Servis)
                    .Include(m => m.Tip)
                    .Where(m => m.PersonelId == personelId)
                    .AsNoTracking()
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Personel bazında müdahaleler getirilirken hata oluştu. PersonelId: {personelId}");
                return Enumerable.Empty<ServisMudahale>();
            }
        }

        //   Yeni müdahale ekle
        public void Add(ServisMudahale mudahale)
        {
            try
            {
                _context.ServisMudahaleleri.Add(mudahale);
                _context.SaveChanges();
                _logger.LogInformation($"Yeni müdahale eklendi. ServisId: {mudahale.ServisId}, PersonelId: {mudahale.PersonelId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yeni müdahale eklenirken hata oluştu.");
                throw;
            }
        }

        //   Müdahale güncelle
        public void Update(ServisMudahale mudahale)
        {
            try
            {
                _context.ServisMudahaleleri.Update(mudahale);
                _context.SaveChanges();
                _logger.LogInformation($"Müdahale güncellendi. Id: {mudahale.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Müdahale güncellenemedi. Id: {mudahale.Id}");
                throw;
            }
        }

        //   Müdahale sil
        public void Delete(int id)
        {
            try
            {
                var entity = _context.ServisMudahaleleri.Find(id);
                if (entity != null)
                {
                    _context.ServisMudahaleleri.Remove(entity);
                    _context.SaveChanges();
                    _logger.LogInformation($"Müdahale silindi. Id: {id}");
                }
                else
                {
                    _logger.LogWarning($"Silinmek istenen müdahale bulunamadı. Id: {id}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Müdahale silme işlemi başarısız oldu. Id: {id}");
                throw;
            }
        }

        //   Servise ait toplam çalışma süresi (dakika bazlı)
        public TimeSpan GetTotalWorkingTime(int servisId)
        {
            try
            {
                var mudahaleler = _context.ServisMudahaleleri
                    .Where(m => m.ServisId == servisId && m.Bitis != null)
                    .ToList();

                var totalMinutes = mudahaleler.Sum(m =>
                    (m.Bitis - m.Baslangic).GetValueOrDefault().TotalMinutes);

                return TimeSpan.FromMinutes(totalMinutes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Toplam çalışma süresi hesaplanırken hata oluştu. ServisId: {servisId}");
                return TimeSpan.Zero;
            }
        }

        //   Servise ait toplam seyahat süresi
        public TimeSpan GetTotalTravelTime(int servisId)
        {
            try
            {
                var servis = _context.Servisler
                    .Include(s => s.Mudahaleler)
                    .FirstOrDefault(s => s.Id == servisId);

                if (servis?.Mudahaleler == null || !servis.Mudahaleler.Any())
                    return TimeSpan.Zero;

                var totalMinutes = servis.Mudahaleler.Sum(m =>
                    (m.Bitis - m.Baslangic)?.TotalMinutes ?? 0);

                return TimeSpan.FromMinutes(totalMinutes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Toplam seyahat süresi hesaplanırken hata oluştu. ServisId: {servisId}");
                return TimeSpan.Zero;
            }
        }

        //   Serviste aktif (bitmemiş) müdahale var mı?
        public bool HasActiveMudahale(int servisId)
        {
            try
            {
                return _context.ServisMudahaleleri
                    .Any(m => m.ServisId == servisId && m.Bitis == null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Aktif müdahale kontrolü başarısız. ServisId: {servisId}");
                return false;
            }
        }

    }
}
