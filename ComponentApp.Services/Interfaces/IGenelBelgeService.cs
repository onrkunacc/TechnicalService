// File: ComponentApp.Services/Interfaces/IGenelBelgeService.cs
using ComponentApp.Data.Models;

namespace ComponentApp.Services.Interfaces
{
    public interface IGenelBelgeService
    {
        Task<List<GenelBelge>> GetAllAsync();
        Task<GenelBelge?> GetByIdAsync(int id);
        Task<GenelBelge> UploadAsync(Stream fileStream, string orijinalDosyaAdi, string belgeAdi,
            DateTime? silinmeTarihi, string? aciklama, int? yukleyenKullaniciId);
        Task DeleteAsync(int id);
        Task<int> DeleteExpiredAsync();   // Süresi geçenleri siler, kaç tane silindiğini döner

        // ── Bildirim sayacı ──────────────────────────────────────────────
        Task<int> GetYeniSayisiAsync(int kullaniciId);
        Task MarkGorunduAsync(int kullaniciId);
    }
}