using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces 
{
    public interface ICihazService
    {
        IEnumerable<Cihaz> GetAllCihazlar();
        Cihaz GetCihazById(int id);
        void AddCihaz(Cihaz Cihaz);
        void UpdateCihaz(Cihaz Cihaz);  
        void DeleteCihaz(int id);
        IEnumerable<(int Id, string Text)> GetCihazSelectItemsByHastane(int hastaneId);
        Task<List<CihazIndexRow>> GetCihazIndexRowsAsync(CancellationToken ct = default);

    }
    public class CihazIndexRow
    {
        public int CihazId { get; set; }
        public string CihazAdi { get; set; } = "";
        public string SeriNo { get; set; } = "";
        public string? Konum { get; set; }
        public string? Durum { get; set; }
        public int? HastaneId { get; set; }
        public string HastaneAdi { get; set; } = "";
        public string? AktifIslem { get; set; }

        // ── YENİ ─────────────────────────────────────────────────────────
        public int? SorumluKullaniciId { get; set; }
        public string? SorumluAdi { get; set; }
        // ─────────────────────────────────────────────────────────────────

        public string? Employment { get; set; }
        public string? ModuleType { get; set; }
        public DateTime? InstallDate { get; set; }
        public DateTime? ImportDate { get; set; }
        public bool IsRefurb { get; set; }
        public string? City { get; set; }
        public int? ProductionAgeYears { get; set; }
        public int? ImportAgeYears { get; set; }
        public DateTime? LastServiceDate { get; set; }
    }
}
