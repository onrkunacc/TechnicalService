using ComponentApp.Data.Models;

namespace ComponentApp.Services.Interfaces
{
    public interface INobetService
    {
        /// Bugünkü nöbetçi(ler) — genellikle 1 kişi ama birden fazla da olabilir
        Task<List<NobetTakvimi>> GetTodayAsync();

        /// Verilen tarihin içinde bulunduğu haftanın (Pzt–Paz) nöbet listesi
        Task<List<NobetTakvimi>> GetWeekAsync(DateTime date);

        /// Belirli ay için tüm nöbet kayıtları
        Task<List<NobetTakvimi>> GetMonthAsync(int year, int month);

        /// Ekle veya güncelle (aynı tarih varsa günceller)
        Task<NobetTakvimi> UpsertAsync(int kullaniciId, DateTime tarih, string? not = null);

        /// Tarih aralığı için (başlangıç ve bitiş dahil) toplu atama; aynı kişi/gün varsa atlanır. Eklenen gün sayısını döner.
        Task<int> UpsertRangeAsync(int kullaniciId, DateTime baslangic, DateTime bitis);

        /// Sil
        Task DeleteAsync(int id);
    }
}