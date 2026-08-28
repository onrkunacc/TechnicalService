using ComponentApp.Data.Context;
using ComponentApp.Data.Interfaces;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class CihazService : ICihazService
    {
        private readonly IRepository<Cihaz> _cihazRepository;
        private readonly ComponentAppDbContext _context;

        public CihazService(IRepository<Cihaz> cihazRepository, ComponentAppDbContext context)
        {
            _cihazRepository = cihazRepository;
            _context = context;
        }

        public IEnumerable<Cihaz> GetAllCihazlar()
        {
            return _cihazRepository.GetAll()
                .Include(c => c.Hastane)
                .Include(c => c.SorumluKullanici);   // ← YENİ
        }

        public Cihaz GetCihazById(int id)
        {
            return _context.Cihazlar
                .Include(c => c.Hastane)
                .Include(c => c.SorumluKullanici)    // ← YENİ
                .FirstOrDefault(c => c.CihazId == id);
        }

        public void AddCihaz(Cihaz cihaz) => _cihazRepository.Add(cihaz);
        public void UpdateCihaz(Cihaz cihaz) => _cihazRepository.Update(cihaz);

        public void DeleteCihaz(int id)
        {
            var cihaz = _cihazRepository.GetById(id);
            if (cihaz != null) _cihazRepository.Delete(cihaz);
        }

        public IEnumerable<(int Id, string Text)> GetCihazSelectItemsByHastane(int hastaneId)
        {
            return _context.Cihazlar
                .AsNoTracking()
                .Where(c => c.HastaneId == hastaneId)
                .OrderBy(c => c.CihazAdi)
                .Select(c => new ValueTuple<int, string>(
                    c.CihazId,
                    $"{(c.CihazAdi ?? "Cihaz")} - {(c.SeriNo ?? "Seri No Yok")}"
                ))
                .ToList();
        }

        public async Task<List<CihazIndexRow>> GetCihazIndexRowsAsync(CancellationToken ct = default)
        {
            // 1) Tüm cihazları tek sorguda çek (N+1 yok)
            var cihazlar = await _context.Cihazlar
                .AsNoTracking()
                .Include(c => c.Hastane)
                .Include(c => c.SorumluKullanici)
                .ToListAsync(ct);

            // 2) Son servis tarihlerini tek sorguda grup bazlı çek
            var sonServisler = await _context.Servisler
                .AsNoTracking()
                .GroupBy(s => s.CihazId)
                .Select(g => new
                {
                    CihazId = g.Key,
                    LastDate = g.Max(s => s.KapanmaTarih
                                         ?? s.CozumTarihi
                                         ?? s.IslemTarih
                                         ?? s.DuzenlemeTarih
                                         ?? s.KayitTarihi)
                })
                .ToDictionaryAsync(x => x.CihazId ?? 0, x => x.LastDate, ct);

            // 3) Bellekte birleştir
            return cihazlar.Select(c => new CihazIndexRow
            {
                CihazId = c.CihazId,
                CihazAdi = c.CihazAdi,
                SeriNo = c.SeriNo,
                Konum = c.Konum,
                Durum = c.Durum,
                HastaneId = c.HastaneId,
                HastaneAdi = c.Hastane?.HastaneAdi ?? "Bilinmiyor",

                SorumluKullaniciId = c.SorumluKullaniciId,
                SorumluAdi = c.SorumluKullanici != null
                    ? $"{c.SorumluKullanici.Isim} {c.SorumluKullanici.Soyisim}"
                    : null,

                Employment = c.Employment,
                ModuleType = c.ModuleType,
                InstallDate = c.InstallDate,
                ImportDate = c.ImportDate,
                IsRefurb = c.IsRefurb,
                City = c.City,
                ProductionAgeYears = c.ProductionAgeYears,
                ImportAgeYears = c.ImportAgeYears,
                AktifIslem = c.AktifIslem,
                Ownership = c.Ownership,

                LastServiceDate = sonServisler.TryGetValue(c.CihazId, out var d) ? d : null
            }).ToList();
        }

        public bool SeriNoExists(string seriNo, int? excludeId = null)
        {
            var q = _context.Cihazlar.Where(c => c.SeriNo == seriNo);
            if (excludeId.HasValue)
                q = q.Where(c => c.CihazId != excludeId.Value);
            return q.Any();
        }


        public List<Servis> GetServislerByCihazId(int cihazId)
        {
            return _context.Servisler
                .AsNoTracking()
                .Where(s => s.CihazId == cihazId)
                .Include(s => s.Durum)
                .Include(s => s.CagriNedeni)
                .Include(s => s.ProblemAciklama)
                .Include(s => s.Personel)
                .Include(s => s.KaydiYapan)
                .Include(s => s.Kapatan)
                .ToList();
        }

        public byte[] GenerateCihazRaporu(int cihazId)
        {
            // Bu metod IPdfService kullanarak PDF üretir.
            // Basit yaklaşım: mevcut IPdfService'e yeni bir metod eklemek en temizi.
            // Aşağıda örnek QuestPDF implementasyonu var — projenizdeki
            // mevcut PDF kütüphanesine göre uyarlayın.

            var cihaz = GetCihazById(cihazId);
            var servisler = GetServislerByCihazId(cihazId);

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            var doc = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(QuestPDF.Helpers.PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("CİHAZ RAPORU")
                            .FontSize(16).Bold().FontColor(QuestPDF.Helpers.Colors.Blue.Darken2);
                        col.Item().PaddingTop(4)
                            .Text($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(9).FontColor(QuestPDF.Helpers.Colors.Grey.Darken2);
                    });

                    page.Content().PaddingTop(15).Column(content =>
                    {
                        // Cihaz bilgileri
                        content.Item().Text("Cihaz Bilgileri").FontSize(12).Bold();
                        content.Item().PaddingTop(4).Table(table =>
                        {
                            table.ColumnsDefinition(c => { c.RelativeColumn(); c.RelativeColumn(); });
                            table.Cell().Text("Cihaz Adı:").SemiBold();
                            table.Cell().Text(cihaz?.CihazAdi ?? "-");
                            table.Cell().Text("Seri No:").SemiBold();
                            table.Cell().Text(cihaz?.SeriNo ?? "-");
                            table.Cell().Text("Hastane:").SemiBold();
                            table.Cell().Text(cihaz?.Hastane?.HastaneAdi ?? "-");
                            table.Cell().Text("Durum:").SemiBold();
                            table.Cell().Text(cihaz?.Durum ?? "-");
                        });

                        content.Item().PaddingTop(16).Text("Servis Geçmişi").FontSize(12).Bold();
                        content.Item().PaddingTop(6).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(70); c.RelativeColumn(2);
                                c.RelativeColumn(2); c.ConstantColumn(60); c.ConstantColumn(65);
                            });
                            table.Header(h =>
                            {
                                h.Cell().Text("Form No").SemiBold();
                                h.Cell().Text("Çağrı Nedeni").SemiBold();
                                h.Cell().Text("Problem").SemiBold();
                                h.Cell().Text("Durum").SemiBold();
                                h.Cell().Text("Tarih").SemiBold();
                            });
                            foreach (var s in servisler.OrderByDescending(x => x.KayitTarihi))
                            {
                                table.Cell().Text(s.FormNo ?? "-").FontSize(8);
                                table.Cell().Text(s.CagriNedeni?.Ad ?? "-").FontSize(8);
                                table.Cell().Text(s.ProblemAciklama?.Ad ?? "-").FontSize(8);
                                table.Cell().Text(s.KapanmaTarih.HasValue ? "Kapalı" : "Açık").FontSize(8);
                                table.Cell().Text(s.KayitTarihi?.ToString("dd.MM.yyyy") ?? "-").FontSize(8);
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Sayfa ").FontSize(8);
                        t.CurrentPageNumber().FontSize(8);
                        t.Span(" / ").FontSize(8);
                        t.TotalPages().FontSize(8);
                    });
                });
            });

            return doc.GeneratePdf();
        }
    }
}
