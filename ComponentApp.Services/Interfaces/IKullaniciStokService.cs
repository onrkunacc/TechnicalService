using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IKullaniciStokService
    {
        //Kullanıcın stokları
        IEnumerable<Kullanici_Stok> GetStokByKullaniciId(int kullaniciId);
        void AddStokToKullanici(int kullaniciId, string parcaAdi, string parcaSeriNo, int adet);
        bool RemoveStokFromKullanici(int kullaniciId,string parcaSeriNo,int adet);
        IEnumerable<Kullanici_Stok> GetAllKullaniciStok();
    }
}
