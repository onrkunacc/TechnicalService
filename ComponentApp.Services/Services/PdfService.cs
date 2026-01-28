using ComponentApp.Services.Interfaces;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.AspNetCore.Hosting;


namespace ComponentApp.Services.Services
{
    public class PdfService : IPdfService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IServisService _servisService;
        private readonly IYedekParcaService _yedekParcaService;

        public PdfService(
            IWebHostEnvironment env,
            IServisService servisService,
            IYedekParcaService yedekParcaService)
        {
            _env = env;
            _servisService = servisService;
            _yedekParcaService = yedekParcaService;
        }

        public byte[] GenerateServisRaporu(int servisId)
        {
            var servis = _servisService.GetById(servisId);
            if (servis == null)
                throw new InvalidOperationException("Servis bulunamadı.");

            // Arka plan form görseli
            var bgPath = Path.Combine(_env.WebRootPath, "templates", "ozem_form.jpg");
            if (!File.Exists(bgPath))
                throw new FileNotFoundException("Form görseli bulunamadı (ozem_form.jpg).", bgPath);

            // PDF
            var doc = new PdfDocument();
            var page = doc.AddPage();

            // A4 ölçüsüne yakın kullan (PdfSharpCore default)
            // PHP FPDF'de sayfa 210x297mm; burada page.Size A4 kabul edilebilir.
            page.Width = XUnit.FromMillimeter(210);
            page.Height = XUnit.FromMillimeter(297);

            using var gfx = XGraphics.FromPdfPage(page);

            // Arka planı bas
            using (var img = XImage.FromFile(bgPath))
            {
                gfx.DrawImage(img, 0, 0, page.Width, page.Height);
            }

            // Fontlar
            var fontRedBig = new XFont("Arial", 15, XFontStyle.Bold);
            var fontSmall = new XFont("Arial", 8, XFontStyle.Regular);

            // Renkler
            var red = new XSolidBrush(XColor.FromArgb(139, 0, 0));
            var black = XBrushes.Black;

            // ================
            // PHP'deki SetXY koordinatları mm gibi davranıyor.
            // PdfSharpCore'da biz mm->point dönüşümü yapıp aynı mantığı koruyoruz.
            // ================
            double mm(double v) => XUnit.FromMillimeter(v).Point;

            // ---- Seri No / ID (PHP: 172,36) ----
            DrawText(gfx, $"{servis.Id}", fontRedBig, red, mm(172), mm(36));

            // ---- Kurum Adı (33,48) ----
            DrawText(gfx, servis.Kurum?.HastaneAdi ?? "-", fontSmall, black, mm(33), mm(48));

            // Telefon (33,58) - sizde kurum telefon alanı var mı bilmiyorum, yoksa '-' basar
            DrawText(gfx, GetSafe(servis.Kurum?.Telefon), fontSmall, black, mm(33), mm(58));

            // Yetkili (33,68) - sizde yetkili yoksa '-' basar
            DrawText(gfx, GetSafe(servis.Kurum?.Yetkili), fontSmall, black, mm(33), mm(68));

            // Cihaz marka/model (33,73) - sizde Marka alanı yoksa cihaz adı basılır
            DrawText(gfx, GetCihazText(servis), fontSmall, black, mm(33), mm(73));

            // Seri No (95,73)
            DrawText(gfx, GetSafe(servis.Cihaz?.SeriNo), fontSmall, black, mm(95), mm(73));

            // Tarihler (sağ taraf)
            if (servis.CagriAlinmaTarih.HasValue)
            {
                DrawText(gfx, servis.CagriAlinmaTarih.Value.ToString("dd/MM/yy"), fontSmall, black, mm(150), mm(54));
                DrawText(gfx, servis.CagriAlinmaTarih.Value.ToString("HH:mm:ss"), fontSmall, black, mm(185), mm(54));
            }

            if (servis.AcmaTarihi.HasValue)
            {
                DrawText(gfx, servis.AcmaTarihi.Value.ToString("dd/MM/yy"), fontSmall, black, mm(150), mm(63));
                DrawText(gfx, servis.AcmaTarihi.Value.ToString("HH:mm:ss"), fontSmall, black, mm(185), mm(63));
            }
            else if (servis.CalismaBaslangic.HasValue)
            {
                // sizde "acmaTarihi" yerine CalismaBaslangic kullanılıyorsa
                DrawText(gfx, servis.CalismaBaslangic.Value.ToString("dd/MM/yy"), fontSmall, black, mm(150), mm(63));
                DrawText(gfx, servis.CalismaBaslangic.Value.ToString("HH:mm:ss"), fontSmall, black, mm(185), mm(63));
            }

            if (servis.CozumTarihi.HasValue)
            {
                DrawText(gfx, servis.CozumTarihi.Value.ToString("dd/MM/yy"), fontSmall, black, mm(150), mm(73));
                DrawText(gfx, servis.CozumTarihi.Value.ToString("HH:mm:ss"), fontSmall, black, mm(185), mm(73));
            }

            // ---- Çağrı nedeni checkbox "X" (PHP mantığı) ----
            var (cnX, cnY) = MapCagriNedeni(servis.CagriNedeniId);
            if (cnX.HasValue && cnY.HasValue)
                DrawText(gfx, "X", fontSmall, black, mm(cnX.Value), mm(cnY.Value));

            // Açıklama (43,96)
            DrawMultiline(gfx, GetSafe(servis.Aciklama), fontSmall, black, mm(43), mm(96), mm(150), mm(15));

            // Yapılan işler (59,115)
            DrawMultiline(gfx, GetSafe(servis.YapilanIsler), fontSmall, black, mm(59), mm(115), mm(140), mm(35));

            // ---- Durum checkbox "X" ----
            var (dX, dY) = MapDurum(servis.DurumId);
            if (dX.HasValue && dY.HasValue)
                DrawText(gfx, "X", fontSmall, black, mm(dX.Value), mm(dY.Value));

            // Seyahat / Çalışma / Toplam (PHP: 64,187 / 162,187 / 182,187)
            var seyahatSaat = servis.SeyahatSaat ?? 0;
            var seyahatDk = servis.SeyahatDakika ?? 0;
            var calismaSaat = servis.CalismaSaat ?? 0;
            var calismaDk = servis.CalismaDakika ?? 0;

            DrawText(gfx, $"{seyahatSaat}:{seyahatDk:D2}", fontSmall, black, mm(64), mm(187));
            DrawText(gfx, $"{calismaSaat}:{calismaDk:D2}", fontSmall, black, mm(162), mm(187));

            var (topSaat, topDk) = ToplamSaatDakika(calismaSaat, calismaDk, seyahatSaat, seyahatDk);
            DrawText(gfx, $"{topSaat}:{topDk:D2}", fontSmall, black, mm(182), mm(187));

            // ---- Parçalar tablosu (PHP: y=196 başlıyor, 5mm satır aralığı) ----
            var parcaY = 196.0;
            var yedekler = _yedekParcaService.GetByServisId(servisId)
                .Take(10) // çok uzamasın
                .ToList();

            foreach (var p in yedekler)
            {
                DrawText(gfx, GetSafe(p.ParcaNo), fontSmall, black, mm(15), mm(parcaY));
                DrawText(gfx, GetSafe(p.Ad), fontSmall, black, mm(67), mm(parcaY));
                DrawText(gfx, $"{p.Adet}", fontSmall, black, mm(185), mm(parcaY));
                parcaY += 5.0;
            }

            // Servisi yapan ad-soyad (50,240)
            var yapan = servis.KaydiYapan != null ? $"{servis.KaydiYapan.Isim} {servis.KaydiYapan.Soyisim}" : "-";
            DrawText(gfx, yapan, fontSmall, black, mm(50), mm(240));

            // Lab personel (140,240)
            DrawText(gfx, GetSafe(servis.LabPersonelAdi), fontSmall, black, mm(140), mm(240));

            // çıktı
            using var ms = new MemoryStream();
            doc.Save(ms);
            return ms.ToArray();
        }

        // ===== Helpers =====

        private static string GetSafe(string? s) => string.IsNullOrWhiteSpace(s) ? "-" : s.Trim();

        private static string GetCihazText(ComponentApp.Data.Models.Servis servis)
        {
            // sizde Marka alanı yok; cihaz adı ile dolduralım
            return string.IsNullOrWhiteSpace(servis.Cihaz?.CihazAdi) ? "-" : servis.Cihaz.CihazAdi!;
        }

        private static (int saat, int dk) ToplamSaatDakika(int calSaat, int calDk, int seySaat, int seyDk)
        {
            var totalDk = calDk + seyDk;
            var totalSaat = calSaat + seySaat;
            if (totalDk >= 60)
            {
                totalDk -= 60;
                totalSaat += 1;
            }
            return (totalSaat, totalDk);
        }

        private static void DrawText(XGraphics gfx, string text, XFont font, XBrush brush, double x, double y)
        {
            gfx.DrawString(text ?? "-", font, brush, new XPoint(x, y));
        }

        private static void DrawMultiline(XGraphics gfx, string text, XFont font, XBrush brush, double x, double y, double w, double h)
        {
            // Basit sığdırma: satır satır yaz
            var lines = (text ?? "-").Replace("\r", "").Split('\n');
            var lineHeight = gfx.MeasureString("Ag", font).Height + 1;

            var maxLines = (int)Math.Floor(h / lineHeight);
            var written = 0;

            foreach (var ln in lines)
            {
                if (written >= maxLines) break;
                gfx.DrawString(ln, font, brush, new XRect(x, y + written * lineHeight, w, lineHeight), XStringFormats.TopLeft);
                written++;
            }
        }

        // PHP map karşılığı
        private static (double? x, double? y) MapCagriNedeni(int? cagriNedeniId)
        {
            // PHP:
            // 2 arıza => (12,83)
            // 3 bakım => (12,87.5)
            // 5 demontaj => (165,83)
            // 6 aplikasyon => (114,87.5)
            // else => (165,87.5)
            if (!cagriNedeniId.HasValue) return (null, null);

            return cagriNedeniId.Value switch
            {
                2 => (12, 83),
                3 => (12, 87.5),
                5 => (165, 83),
                6 => (114, 87.5),
                _ => (165, 87.5),
            };
        }

        private static (double? x, double? y) MapDurum(int? durumId)
        {
            // PHP:
            // 1 parça bekliyor => (165,155.5)
            // 2 arıza giderildi => (12,155.5)
            // 3 telefonda çözüldü => (63,160)
            // 4 bakım tamamlandı => (12,160)
            // 5 montaj tamamlandı => (63,155.5)
            // 6 demontaj tamamlandı => (165,160)
            // 7 eğitim tamamlandı => (114,155.5)
            if (!durumId.HasValue) return (null, null);

            return durumId.Value switch
            {
                1 => (165, 155.5),
                2 => (12, 155.5),
                3 => (63, 160),
                4 => (12, 160),
                5 => (63, 155.5),
                6 => (165, 160),
                7 => (114, 155.5),
                _ => (null, null),
            };
        }
    }
}
