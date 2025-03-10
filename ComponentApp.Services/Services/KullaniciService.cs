using ComponentApp.Data.Interfaces;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace ComponentApp.Services.Services
{
    public class KullaniciService : IKullaniciService
    {
        private readonly IRepository<Kullanicilar> _kullaniciRepository;

        public KullaniciService(IRepository<Kullanicilar> kullaniciRepository)
        {
            _kullaniciRepository = kullaniciRepository;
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
            return _kullaniciRepository.GetAll();
        }

        public Kullanicilar ValidateUser(string username, string password)
        {
            // Kullanıcı adı ve şifre ile veritabanında kontrol yapıyoruz
            return _kullaniciRepository.GetAll()
                                       .FirstOrDefault(k => k.KullaniciAdi == username && k.Sifre == password);
        }
    }
}
