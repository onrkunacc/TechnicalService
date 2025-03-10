using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IStokService
    {
        List<Stok_Parcalar> GetAll(); // Tüm stok parçalarını getirir

        void ParcaEkle(string parcaAdi, string parcaSeriNo, int adet); // Stoğa parça ekler

        void ParcaCikar(string parcaSeriNo, int adet); // Stoktan parça çıkarır

        List<Kullanici_Stok> GetKullaniciStok(int kullaniciId); // Kullanıcının stok durumunu getirir

        void KullaniciyaParcaEkle(int kullaniciId, string parcaSeriNo, int adet); // Kullanıcıya parça ekler

        void KullaniciyaParcaCikar(int kullaniciId, string parcaSeriNo, int adet); // Kullanıcıdan parça çıkarır
    }
}
