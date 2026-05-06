using ComponentApp.Data.Models;

namespace ComponentApp.Services.Interfaces
{
    public interface IYardimciBirimHareketService
    {
        Task<List<YardimciBirimHareket>> GetByYardimciBirimAsync(int yardimciBirimId);
        Task<List<YardimciBirimHareket>> GetAllAsync(
            int[]? hastaneIds = null,
            DateTime? baslangic = null,
            DateTime? bitis = null);
        Task<YardimciBirimHareket> AddAsync(YardimciBirimHareket hareket);
        Task DeleteAsync(int id);
    }
}
