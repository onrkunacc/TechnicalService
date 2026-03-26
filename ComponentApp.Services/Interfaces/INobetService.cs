using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        /// Sil
        Task DeleteAsync(int id);
    }
}
