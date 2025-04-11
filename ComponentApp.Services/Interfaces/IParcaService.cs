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
    }
}
