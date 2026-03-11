using System.Globalization;
using ComponentApp.Common.DTO;
using ComponentApp.Services.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ComponentApp.Services.Services
{
    public class RaporPdfService : IRaporPdfService
    {
        public byte[] GenerateRaporPdf(RaporPdfDto dto)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var tr = CultureInfo.GetCultureInfo("tr-TR");
            var muted = Colors.Grey.Darken2;
            var border = Colors.Grey.Lighten2;

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(28);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9.5f));

                    // ── Header (tek seferde tanımlanmalı) ────────────────────────────
                    page.Header().Column(header =>
                    {
                        header.Item().PaddingBottom(10).Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text(dto.Baslik)
                                    .FontSize(17).Bold().FontColor(Colors.Grey.Darken4);
                                col.Item().PaddingTop(2)
                                    .Text($"Üretim: {dto.UretimTarihi:dd.MM.yyyy HH:mm}")
                                    .FontSize(8.5f).FontColor(muted);
                            });

                            row.ConstantItem(190).AlignRight().Column(col =>
                            {
                                var f = dto.Filter;
                                var from = f.Baslangic?.ToString("dd.MM.yyyy", tr) ?? "-";
                                var to = f.Bitis?.ToString("dd.MM.yyyy", tr) ?? "-";

                                col.Item().Text("Tarih Aralığı").FontSize(8).FontColor(muted);
                                col.Item().PaddingTop(1)
                                    .Text($"{from}  →  {to}").FontSize(9.5f).SemiBold();

                                if (!string.IsNullOrWhiteSpace(f.SeriNo))
                                {
                                    col.Item().PaddingTop(3)
                                        .Text($"Seri No: {f.SeriNo}")
                                        .FontSize(8.5f).FontColor(Colors.Blue.Darken2).SemiBold();
                                }
                            });
                        });

                        // Ayırıcı çizgi — header içinde tanımlı
                        header.Item().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Height(1);
                    });

                    // ── Content ──────────────────────────────────────────────────────────
                    page.Content().PaddingTop(14).Column(stack =>
                    {
                        // KPI satırı
                        stack.Item().Row(row =>
                        {
                            row.RelativeItem().Element(c => KpiCard(c, "Toplam Servis", dto.ToplamServis.ToString(), Colors.Blue.Darken2));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => KpiCard(c, "Devam Eden", dto.DevamEden.ToString(), Colors.Orange.Darken2));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => KpiCard(c, "Kapanmış", dto.Kapanmis.ToString(), Colors.Green.Darken2));
                        });

                        stack.Item().PaddingTop(14)
                            .Text("Kıyaslamalar").FontSize(13).Bold();

                        // Karşılaştırma tabloları — 2 sütun
                        stack.Item().PaddingTop(6).Row(row =>
                        {
                            row.RelativeItem().Element(c => SmallTable(c, "Personel Bazlı (Açılan Servis)", dto.PersonelKarsilastirma, border));
                            row.ConstantItem(12);
                            row.RelativeItem().Element(c => SmallTable(c, "Cihaz Bazlı", dto.CihazKarsilastirma, border));
                        });

                        stack.Item().PaddingTop(10).Row(row =>
                        {
                            row.RelativeItem().Element(c => SmallTable(c, "Hastane Bazlı", dto.HastaneKarsilastirma, border));
                            row.ConstantItem(12);
                            row.RelativeItem().Element(c => SmallTable(c, "Problem Bazlı", dto.ProblemKarsilastirma, border));
                        });

                        // Detay tablo
                        if (dto.Detaylar != null && dto.Detaylar.Count > 0)
                        {
                            stack.Item().PaddingTop(16)
                                .Text($"Detay Liste ({dto.Detaylar.Count} kayıt)").FontSize(12).Bold();
                            stack.Item().PaddingTop(6).Element(c => DetailTable(c, dto.Detaylar, border, tr));
                        }
                    });

                    // ── Footer ───────────────────────────────────────────────────────────
                    page.Footer().PaddingTop(6).Row(row =>
                    {
                        row.RelativeItem().AlignLeft()
                            .Text($"ÖZEM Teknik Servis · {dto.UretimTarihi:dd.MM.yyyy HH:mm}")
                            .FontSize(8).FontColor(muted);

                        row.ConstantItem(120).AlignRight().Text(t =>
                        {
                            t.Span("Sayfa ").FontSize(8).FontColor(muted);
                            t.CurrentPageNumber().FontSize(8).FontColor(muted);
                            t.Span(" / ").FontSize(8).FontColor(muted);
                            t.TotalPages().FontSize(8).FontColor(muted);
                        });
                    });
                });
            });

            return doc.GeneratePdf();
        }

        // ── KPI kartı ────────────────────────────────────────────────────────────────────
        private static void KpiCard(IContainer container, string title, string value, string accentColor)
        {
            container
                .Border(1).BorderColor(Colors.Grey.Lighten2)
                .Background(Colors.Grey.Lighten5)
                .Padding(12)
                .Column(col =>
                {
                    col.Item().Text(title).FontSize(9).FontColor(Colors.Grey.Darken2);
                    col.Item().PaddingTop(5)
                        .Text(value).FontSize(22).Bold().FontColor(accentColor);
                });
        }

        // ── Küçük karşılaştırma tablosu ──────────────────────────────────────────────────
        private static void SmallTable(IContainer container, string title, List<KeyValueItem> items, string border)
        {
            items ??= new List<KeyValueItem>();

            container
                .Border(1).BorderColor(border)
                .Padding(10)
                .Column(col =>
                {
                    col.Item().Text(title).FontSize(10.5f).SemiBold();

                    col.Item().PaddingTop(6).Table(t =>
                    {
                        t.ColumnsDefinition(cols =>
                        {
                            cols.RelativeColumn();
                            cols.ConstantColumn(55);
                        });

                        t.Header(h =>
                        {
                            h.Cell().Element(CellHeader).Text("Ad");
                            h.Cell().Element(CellHeader).AlignRight().Text("Sayı");
                        });

                        if (items.Count == 0)
                        {
                            t.Cell().ColumnSpan(2).Element(CellBody)
                                .Text("Kayıt bulunamadı.").FontColor(Colors.Grey.Medium);
                        }
                        else
                        {
                            foreach (var it in items.OrderByDescending(x => x.Sayı).Take(10))
                            {
                                t.Cell().Element(CellBody).Text(it.Ad);
                                t.Cell().Element(CellBody).AlignRight().Text(it.Sayı.ToString()).SemiBold();
                            }
                        }
                    });
                });

            static IContainer CellHeader(IContainer c) =>
                c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                 .PaddingVertical(3)
                 .DefaultTextStyle(x => x.SemiBold().FontSize(9));

            static IContainer CellBody(IContainer c) =>
                c.BorderBottom(1).BorderColor(Colors.Grey.Lighten4)
                 .PaddingVertical(3);
        }

        // ── Detay tablosu ────────────────────────────────────────────────────────────────
        private static void DetailTable(IContainer container, List<RaporServisRow> rows, string border, CultureInfo tr)
        {
            container.Border(1).BorderColor(border).Table(t =>
            {
                t.ColumnsDefinition(cols =>
                {
                    cols.ConstantColumn(62);  // FormNo
                    cols.RelativeColumn(2.2f); // Kurum
                    cols.RelativeColumn(1.8f); // Cihaz
                    cols.ConstantColumn(68);  // Seri No
                    cols.ConstantColumn(60);  // Durum
                    cols.ConstantColumn(72);  // Kayıt
                });

                t.Header(h =>
                {
                    h.Cell().Element(H).Text("Form No");
                    h.Cell().Element(H).Text("Kurum");
                    h.Cell().Element(H).Text("Cihaz");
                    h.Cell().Element(H).Text("Seri No");
                    h.Cell().Element(H).Text("Durum");
                    h.Cell().Element(H).Text("Kayıt");
                });

                foreach (var r in rows.Take(60))
                {
                    t.Cell().Element(B).Text(r.FormNo).FontSize(8.5f);
                    t.Cell().Element(B).Text(r.Kurum);
                    t.Cell().Element(B).Text(r.Cihaz);
                    t.Cell().Element(B).Text(r.SeriNo ?? "-").FontSize(8.5f);
                    t.Cell().Element(B).Text(r.Durum);
                    t.Cell().Element(B).Text(r.KayitTarihi?.ToString("dd.MM.yyyy", tr) ?? "-").FontSize(8.5f);
                }

                static IContainer H(IContainer c) =>
                    c.Background(Colors.Grey.Lighten3)
                     .Padding(4)
                     .DefaultTextStyle(x => x.SemiBold().FontSize(8.5f));

                static IContainer B(IContainer c) =>
                    c.BorderBottom(1).BorderColor(Colors.Grey.Lighten4)
                     .Padding(4)
                     .DefaultTextStyle(x => x.FontSize(9));
            });
        }
    }
}
