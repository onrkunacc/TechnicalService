using ComponentApp.Data.Models;
using System.Collections.Generic;
using System.Linq;  

namespace ComponentApp.Services.Interfaces
{
    public interface IParcaService
    {
        IQueryable<Parca> GetAllParcalar();  // Değişiklik: IQueryable olarak güncellendi
        Parca GetParcaById(int id);
        void AddParca(Parca parca);
        void UpdateParca(Parca parca);
        void DeleteParcaById(int id);
        void AddIstek(Istek istek);
        List<Stok_Parcalar> GetStokParcalar();

        // - - - - - Merkezi Stok Yönetimi için eklenen metotlar - - - - - 
        /// <summary>Belirtilen parçadan istenen adet kadar stokta var mı?</summary>
        bool StokYeterliMi(int parcaId, int istenenAdet);
        
        /// <summary>Stoktan adet düşer. Yetersizse InvalidOperationException fırlatır.</summary>
        void StoktanDus(int parcaId, int adet);

        /// <summary>Parça geldiğinde stoğa ekler. Kayıt yoksa otomatik oluşturur.</summary>
        void StogaEkle(int parcaId, int adet);

        /// <summary>Bir parçanın güncel stok adedini döner (yoksa 0).</summary>
        int GetStokAdedi(int parcaId);
    }
}
