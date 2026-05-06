using ClosedXML.Excel;
using ComponentApp.Common.DTO;
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace ComponentApp.Services.Services
{
    public class HastaneKayitExportService : IHastaneKayitExportService
    {
        private readonly IWebHostEnvironment _env;

        public HastaneKayitExportService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public byte[] CreatePdf(List<HastaneKayitRowDto> rows, HastaneKayitFilterDto filter)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            rows ??= new List<HastaneKayitRowDto>();
            var tr = CultureInfo.GetCultureInfo("tr-TR");
            var logoPath = GetLogoPath();
            byte[]? logoBytes = TryReadFileBytes(logoPath);

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9));

                    page.Header().Column(header =>
                    {
                        header.Item().Row(row =>
                        {
                            if (logoBytes is not null)
                            {
                                row.ConstantItem(90).Height(45).Image(logoBytes, ImageScaling.FitArea);
                            }
                            else
                            {
                                row.ConstantItem(90).Height(45);
                            }

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().AlignCenter().Text("HASTANE KAYITLARI RAPORU")
                                    .FontSize(16)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken2);

                                col.Item().AlignCenter().PaddingTop(4)
                                    .Text($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}")
                                    .FontSize(9)
                                    .FontColor(Colors.Grey.Darken2);
                            });
                        });

                        header.Item().PaddingTop(8).Element(c => BuildFilterInfo(c, filter, tr));

                        header.Item().PaddingTop(8)
                            .BorderBottom(1)
                            .BorderColor(Colors.Grey.Lighten2);
                    });

                    page.Content().PaddingTop(10).Column(content =>
                    {
                        content.Item().Row(row =>
                        {
                            row.RelativeItem().Element(c => BuildSummaryCard(c, "Toplam Kayıt", rows.Count.ToString(), Colors.Blue.Darken2));
                            row.ConstantItem(8);
                            row.RelativeItem().Element(c => BuildSummaryCard(c, "Hastane", rows.Count(x => x.KayitTuru == "Hastane").ToString(), Colors.Indigo.Darken2));
                            row.ConstantItem(8);
                            row.RelativeItem().Element(c => BuildSummaryCard(c, "Yardımcı Birim", rows.Count(x => x.KayitTuru == "Yardımcı Birim").ToString(), Colors.Orange.Darken2));
                            row.ConstantItem(8);
                            row.RelativeItem().Element(c => BuildSummaryCard(c, "Cihaz", rows.Count(x => x.KayitTuru == "Cihaz").ToString(), Colors.Green.Darken2));
                        });

                        content.Item().PaddingTop(12).Text("Detay Liste")
                            .FontSize(12)
                            .Bold();

                        content.Item().PaddingTop(6).Element(c => BuildDetailTable(c, rows, tr));
                    });

                    page.Footer().Row(row =>
                    {
                        row.RelativeItem().AlignLeft().Text("ÖZEM Teknik Servis")
                            .FontSize(8)
                            .FontColor(Colors.Grey.Darken1);

                        row.ConstantItem(100).AlignRight().Text(t =>
                        {
                            t.Span("Sayfa ").FontSize(8).FontColor(Colors.Grey.Darken1);
                            t.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                            t.Span(" / ").FontSize(8).FontColor(Colors.Grey.Darken1);
                            t.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
                        });
                    });
                });
            });

            return doc.GeneratePdf();
        }

        public byte[] CreateExcel(List<HastaneKayitRowDto> rows)
        {
            rows ??= new List<HastaneKayitRowDto>();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("HastaneKayitlari");
            var logoPath = GetLogoPath();   
            var currentRow = 1;

            // Başlık
            ws.Cell(currentRow, 1).Value = "HASTANE KAYITLARI RAPORU";
            ws.Range(currentRow, 1, currentRow, 11).Merge();
            ws.Cell(currentRow, 1).Style.Font.Bold = true;
            ws.Cell(currentRow, 1).Style.Font.FontSize = 16;
            ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            currentRow++;

            ws.Cell(currentRow, 1).Value = $"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}";
            ws.Range(currentRow, 1, currentRow, 11).Merge();
            ws.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(currentRow, 1).Style.Font.FontSize = 10;
            currentRow += 2;

            // Logo
            if (File.Exists(logoPath))
            {
                try
                {
                    var picture = ws.AddPicture(logoPath)
                        .MoveTo(ws.Cell(1, 1))
                        .Scale(0.35);
                }
                catch
                {
                    // Logo okunamazsa rapor devam etsin
                }
            }

            // Özet
            ws.Cell(currentRow, 1).Value = "Toplam Kayıt";
            ws.Cell(currentRow, 2).Value = rows.Count;
            ws.Cell(currentRow, 3).Value = "Hastane";
            ws.Cell(currentRow, 4).Value = rows.Count(x => x.KayitTuru == "Hastane");
            ws.Cell(currentRow, 5).Value = "Yardımcı Birim";
            ws.Cell(currentRow, 6).Value = rows.Count(x => x.KayitTuru == "Yardımcı Birim");
            ws.Cell(currentRow, 7).Value = "Cihaz";
            ws.Cell(currentRow, 8).Value = rows.Count(x => x.KayitTuru == "Cihaz");

            ws.Range(currentRow, 1, currentRow, 8).Style.Font.Bold = true;
            ws.Range(currentRow, 1, currentRow, 8).Style.Fill.BackgroundColor = XLColor.LightGray;
            currentRow += 2;

            // Başlıklar
            var headers = new[]
            {
                "Kayıt Türü",
                "Hastane",
                "Ad",
                "Marka",
                "Model",
                "Seri No",
                "Durum",
                "Konum",
                "Tarih",
                "Son Bakım",
                "Notlar"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(currentRow, i + 1).Value = headers[i];
                ws.Cell(currentRow, i + 1).Style.Font.Bold = true;
                ws.Cell(currentRow, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E79");
                ws.Cell(currentRow, i + 1).Style.Font.FontColor = XLColor.White;
                ws.Cell(currentRow, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(currentRow, i + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            var headerRow = currentRow;
            currentRow++;

            // Satırlar
            foreach (var item in rows)
            {
                ws.Cell(currentRow, 1).Value = item.KayitTuru;
                ws.Cell(currentRow, 2).Value = item.HastaneAdi;
                ws.Cell(currentRow, 3).Value = item.Adi;
                ws.Cell(currentRow, 4).Value = item.Marka;
                ws.Cell(currentRow, 5).Value = item.Model;
                ws.Cell(currentRow, 6).Value = item.SeriNo;
                ws.Cell(currentRow, 7).Value = item.Durum;
                ws.Cell(currentRow, 8).Value = item.Konum;
                ws.Cell(currentRow, 9).Value = item.Tarih?.ToString("dd.MM.yyyy");
                ws.Cell(currentRow, 10).Value = item.SonBakimTarihi?.ToString("dd.MM.yyyy");
                ws.Cell(currentRow, 11).Value = item.Notlar;

                for (int col = 1; col <= 11; col++)
                {
                    ws.Cell(currentRow, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Cell(currentRow, col).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    ws.Cell(currentRow, col).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                }

                currentRow++;
            }

            // Table style
            if (rows.Any())
            {
                var tableRange = ws.Range(headerRow, 1, currentRow - 1, 11);
                var table = tableRange.CreateTable();
                table.Theme = XLTableTheme.TableStyleMedium2;
            }

            ws.Columns().AdjustToContents();

            // Genişlikleri kontrollü artır
            ws.Column(1).Width = 15;
            ws.Column(2).Width = 28;
            ws.Column(3).Width = 28;
            ws.Column(4).Width = 18;
            ws.Column(5).Width = 18;
            ws.Column(6).Width = 18;
            ws.Column(7).Width = 14;
            ws.Column(8).Width = 24;
            ws.Column(9).Width = 14;
            ws.Column(10).Width = 14;
            ws.Column(11).Width = 30;

            ws.Rows().Style.Alignment.WrapText = true;

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private static byte[]? TryReadFileBytes(string path)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                    return File.ReadAllBytes(path);
            }
            catch
            {
            }

            return null;
        }

        private static void BuildFilterInfo(IContainer container, HastaneKayitFilterDto filter, CultureInfo tr)
        {
            var baslangic = filter.BaslangicTarihi?.ToString("dd.MM.yyyy", tr) ?? "Tümü";
            var bitis = filter.BitisTarihi?.ToString("dd.MM.yyyy", tr) ?? "Tümü";
            var kayitTuru = string.IsNullOrWhiteSpace(filter.KayitTuru) ? "Tümü" : filter.KayitTuru;
            var durum = string.IsNullOrWhiteSpace(filter.Durum) ? "Tümü" : filter.Durum;
            var arama = string.IsNullOrWhiteSpace(filter.AramaMetni) ? "-" : filter.AramaMetni;
            var hastane = filter.HastaneIds?.ToString() ?? "Tümü";

            container
                .Background(Colors.Grey.Lighten4)
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(8)
                .Column(col =>
                {
                    col.Item().Text("Filtre Özeti").Bold().FontSize(10);
                    col.Item().PaddingTop(4).Text($"Hastane Id: {hastane}");
                    col.Item().Text($"Kayıt Türü: {kayitTuru}");
                    col.Item().Text($"Durum: {durum}");
                    col.Item().Text($"Tarih Aralığı: {baslangic} - {bitis}");
                    col.Item().Text($"Arama: {arama}");
                });
        }

        private static void BuildSummaryCard(IContainer container, string title, string value, string color)
        {
            container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Background(Colors.Grey.Lighten5)
                .Padding(10)
                .Column(col =>
                {
                    col.Item().Text(title)
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken2);

                    col.Item().PaddingTop(4)
                        .Text(value)
                        .FontSize(18)
                        .Bold()
                        .FontColor(color);
                });
        }

        private static void BuildDetailTable(IContainer container, List<HastaneKayitRowDto> rows, CultureInfo tr)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(70);   // Kayıt Türü
                    columns.RelativeColumn(2);    // Hastane
                    columns.RelativeColumn(2);    // Ad
                    columns.RelativeColumn(1.2f); // Marka
                    columns.RelativeColumn(1.2f); // Model
                    columns.ConstantColumn(75);   // Seri No
                    columns.ConstantColumn(60);   // Durum
                    columns.RelativeColumn(1.6f); // Konum
                    columns.ConstantColumn(65);   // Tarih
                    columns.ConstantColumn(65);   // Son Bakım
                    columns.RelativeColumn(2);    // Notlar
                });

                table.Header(header =>
                {
                    header.Cell().Element(HeaderCellStyle).Text("Kayıt Türü").SemiBold().FontSize(8.5f);
                    header.Cell().Element(HeaderCellStyle).Text("Hastane").SemiBold().FontSize(8.5f);
                    header.Cell().Element(HeaderCellStyle).Text("Ad").SemiBold().FontSize(8.5f);
                    header.Cell().Element(HeaderCellStyle).Text("Marka").SemiBold().FontSize(8.5f);
                    header.Cell().Element(HeaderCellStyle).Text("Model").SemiBold().FontSize(8.5f);
                    header.Cell().Element(HeaderCellStyle).Text("Seri No").SemiBold().FontSize(8.5f);
                    header.Cell().Element(HeaderCellStyle).Text("Durum").SemiBold().FontSize(8.5f);
                    header.Cell().Element(HeaderCellStyle).Text("Konum").SemiBold().FontSize(8.5f);
                    header.Cell().Element(HeaderCellStyle).Text("Tarih").SemiBold().FontSize(8.5f);
                    header.Cell().Element(HeaderCellStyle).Text("Son Bakım").SemiBold().FontSize(8.5f);
                    header.Cell().Element(HeaderCellStyle).Text("Notlar").SemiBold().FontSize(8.5f);
                });

                if (!rows.Any())
                {
                    table.Cell().ColumnSpan(11).Element(CellStyle)
                        .AlignCenter()
                        .Text("Kayıt bulunamadı.");
                    return;
                }

                foreach (var row in rows)
                {
                    table.Cell().Element(CellStyle).Text(row.KayitTuru ?? "-").FontSize(8.5f);
                    table.Cell().Element(CellStyle).Text(row.HastaneAdi ?? "-").FontSize(8.5f);
                    table.Cell().Element(CellStyle).Text(row.Adi ?? "-").FontSize(8.5f);
                    table.Cell().Element(CellStyle).Text(row.Marka ?? "-").FontSize(8.5f);
                    table.Cell().Element(CellStyle).Text(row.Model ?? "-").FontSize(8.5f);
                    table.Cell().Element(CellStyle).Text(row.SeriNo ?? "-").FontSize(8.5f);
                    table.Cell().Element(CellStyle).Text(row.Durum ?? "-").FontSize(8.5f);
                    table.Cell().Element(CellStyle).Text(row.Konum ?? "-").FontSize(8.5f);
                    table.Cell().Element(CellStyle).Text(row.Tarih?.ToString("dd.MM.yyyy", tr) ?? "-").FontSize(8.5f);
                    table.Cell().Element(CellStyle).Text(row.SonBakimTarihi?.ToString("dd.MM.yyyy", tr) ?? "-").FontSize(8.5f);
                    table.Cell().Element(CellStyle).Text(row.Notlar ?? "-").FontSize(8.5f);
                }
            });

            static IContainer HeaderCellStyle(IContainer container)
            {
                return container
                    .Background(Colors.Grey.Lighten3)
                    .Border(1)
                    .BorderColor(Colors.Grey.Lighten2)
                    .Padding(4);
            }

            static IContainer CellStyle(IContainer container)
            {
                return container
                    .BorderBottom(1)
                    .BorderColor(Colors.Grey.Lighten3)
                    .Padding(4);
            }
        }

        private string GetLogoPath()
        {
            return Path.Combine(_env.WebRootPath, "logo", "ozem.jpeg");
        }
    }
}