using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IKullaniciService
    {
        IEnumerable<Kullanicilar> GetAllKullanicilar();
        Kullanicilar GetKullaniciById(int id);
        void AddKullanici(Kullanicilar kullanici); 
        void DeleteKullanici(int id);
        void UpdateKullanici(Kullanicilar kullanici);
        Kullanicilar ValidateUser(string username, string password);
        Task<Kullanicilar?> GetByIdAsync(int id);
        int GetCurrentUserId();
        IEnumerable<Kullanicilar> GetAktifKullanicilar();
        void SetKullaniciAktif(int kullaniciId, bool aktif);
    }
}
