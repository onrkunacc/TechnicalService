using ComponentApp.Data.Context;
using ComponentApp.Data.Interfaces;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using static System.Net.WebRequestMethods;

namespace ComponentApp.Services.Services
{
    public class KullaniciService : IKullaniciService
    {
        private readonly IHttpContextAccessor _http;
        private readonly IRepository<Kullanicilar> _kullaniciRepository;
        private readonly ComponentAppDbContext _db;
        public KullaniciService(IRepository<Kullanicilar> kullaniciRepository,ComponentAppDbContext db, IHttpContextAccessor http)
        {
            _kullaniciRepository = kullaniciRepository;
            _db = db;
            _http = http;
        }

        public Kullanicilar GetKullaniciById(int id)
        {
            return _kullaniciRepository.GetById(id);
        }

        public void AddKullanici(Kullanicilar kullanici)
        {
            _kullaniciRepository.Add(kullanici);
        }

        public void UpdateKullanici(Kullanicilar kullanici)
        {
            _kullaniciRepository.Update(kullanici);
        }

        public void DeleteKullanici(int id)
        {
            var kullanici = _kullaniciRepository.GetById(id);
            if (kullanici != null)
            {
                _kullaniciRepository.Delete(kullanici);
            }
        }

        public IEnumerable<Kullanicilar> GetAllKullanicilar()
        {
            return _kullaniciRepository.GetAllIncluding(k => k.Rol).ToList();
        }


        public Kullanicilar ValidateUser(string username, string password)
        {
            return _kullaniciRepository
                .GetAllIncluding(k => k.Rol)
                .FirstOrDefault(k => k.KullaniciAdi == username && k.Sifre == password);
        }

        public async Task<Kullanicilar?> GetByIdAsync(int id)
        {
            return await _db.Kullanicilar
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.KullaniciId == id);
        }
        public int GetCurrentUserId()
        {
            var id = _http.HttpContext?.Session?.GetInt32("UserId");
            if (!id.HasValue || id.Value <= 0)
                throw new InvalidOperationException("Session UserId bulunamadı.");
            return id.Value;
        }


        public IEnumerable<Kullanicilar> GetAktifKullanicilar()
        {
            return GetAllKullanicilar().Where(k => k.Aktif);
            // NOT: GetAllKullanicilar() zaten mevcut metodunuzu çağırır.
            // Eğer GetAllKullanicilar() bir IQueryable dönüyorsa .Where(k => k.Aktif)
            // veritabanı seviyesinde filtrelenir, sorun yok.
        }

        public void SetKullaniciAktif(int kullaniciId, bool aktif)
        {
            var k = _kullaniciRepository.GetById(kullaniciId);
            if (k == null) return;
            k.Aktif = aktif;
            _kullaniciRepository.Update(k);
        }
    }
}
