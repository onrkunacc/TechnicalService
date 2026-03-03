using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using PdfSharpCore.Drawing;
using PdfSharpCore.Fonts;
using PdfSharpCore.Pdf;
using System.Text.RegularExpressions;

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
            // ======================
            // DATA
            // ======================
            var servis = _servisService.GetById(servisId);
            if (servis == null)
                throw new InvalidOperationException("Servis bulunamadı.");

            var parts = (_yedekParcaService.GetByServisId(servisId) ?? new List<YedekParca>()).ToList();

            // ======================
            // RESOURCES
            // ======================
            var logoPath = Path.Combine(_env.WebRootPath, "templates", "ozem.jpeg");
            if (!File.Exists(logoPath))
                throw new FileNotFoundException("Logo bulunamadı (wwwroot/templates/ozem.jpeg).", logoPath);

            TryConfigureFontResolver(_env.WebRootPath);

            // ======================
            // PDF INIT
            // ======================
            var doc = new PdfDocument();
            doc.Info.Title = "Servis Raporu";

            double mm(double v) => XUnit.FromMillimeter(v).Point;

            // Theme
            var cBorder = XColor.FromArgb(210, 210, 210);
            var cText = XColors.Black;
            var cMuted = XColor.FromArgb(110, 110, 110);
            var cPrimary = XColor.FromArgb(10, 84, 78);

            var penBorder = new XPen(cBorder, 0.7);
            var penStrong = new XPen(XColor.FromArgb(90, 90, 90), 1.0);

            var fontFamily = CustomFontResolver.IsReady ? "DejaVu Sans" : "Arial";

            // ======================
            // SINGLE PAGE STYLE (smaller & tighter)
            // ======================
            var s = new LayoutStyle
            {
                MarginL = mm(8),
                MarginR = mm(8),
                MarginT = mm(8),
                MarginB = mm(8),

                GapAfterSection = mm(4),
                BoxRadius = mm(2.5),

                HeaderH = mm(18),
                KurumH = mm(28),
                CagriH = mm(14),
                SurelerH = mm(22),
                ImzaH = mm(26),

                // fixed (critical): these guarantee single page
                ProblemBoxH = mm(52),
                YapilanBoxH = mm(56),
                PartsBoxH = mm(40), // includes title + table
                PartsMaxRows = 5,

                // fonts
                TitleSize = 15,
                HSize = 9.5,
                BaseSize = 8.2,
                SmallSize = 7.4,
                TinySize = 6.6,
                NoSize = 9.2
            };

            var fontTitle = new XFont(fontFamily, s.TitleSize, XFontStyle.Bold);
            var fontH = new XFont(fontFamily, s.HSize, XFontStyle.Bold);
            var font = new XFont(fontFamily, s.BaseSize, XFontStyle.Regular);
            var fontSmall = new XFont(fontFamily, s.SmallSize, XFontStyle.Regular);
            var fontTiny = new XFont(fontFamily, s.TinySize, XFontStyle.Regular);
            var fontNo = new XFont(fontFamily, s.NoSize, XFontStyle.Bold);

            var brushText = new XSolidBrush(cText);
            var brushMuted = new XSolidBrush(cMuted);
            var brushPrimary = new XSolidBrush(cPrimary);

            // ======================
            // SINGLE PAGE BUILDER
            // ======================
            var b = new SinglePagePdfBuilder(
                doc,
                s,
                penBorder, penStrong,
                brushText, brushMuted, brushPrimary,
                fontTitle, fontH, font, fontSmall, fontTiny, fontNo);

            var formNo = GetFormNoSuffix(servis.FormNo, servis.Id);

            // ======================
            // DRAW (NEVER creates new page)
            // ======================
            DrawHeader(b, logoPath, formNo);
            DrawKurumVeTarihler(b, servis);
            DrawCagriNedeni(b, servis);

            // fixed-height + ellipsis
            DrawTextSectionFixed(
                b,
                title: "Problemin Açıklaması",
                text: servis.Detay ?? "-",
                boxH: s.ProblemBoxH);

            DrawTextSectionFixed(
                b,
                title: "Tavsiye Edilen / Yapılan İşlemler",
                text: servis.YapilanIsler ?? "-",
                boxH: s.YapilanBoxH);

            DrawSureler(b, servis);

            // fixed-height + limited rows
            DrawYedekParcaTableFixed(b, parts, s.PartsBoxH, s.PartsMaxRows);

            DrawSignatures(b, servis);

            b.DrawFooter("Not: Bu rapor sistem tarafından üretilmiştir.");

            using var ms = new MemoryStream();
            doc.Save(ms);
            return ms.ToArray();
        }

        // ==========================================================
        // Sections (Single Page)
        // ==========================================================

        private static void DrawHeader(SinglePagePdfBuilder b, string logoPath, string formNo)
        {
            double mm(double v) => XUnit.FromMillimeter(v).Point;

            var headerH = b.Style.HeaderH;
            b.RequireSpace(headerH);

            b.DrawRoundedRect(b.Left, b.Y, b.Width, headerH, b.Style.BoxRadius);

            // Logo
            using (var logo = XImage.FromFile(logoPath))
            {
                var logoBoxW = mm(24);
                var logoBoxH = mm(12);
                var lx = b.Left + mm(3.5);
                var ly = b.Y + mm(3);
                DrawImageFit(b.Gfx, logo, lx, ly, logoBoxW, logoBoxH);
            }

            b.Gfx.DrawString("SERVİS RAPORU", b.FontTitle, b.BrushText,
                new XRect(b.Left, b.Y, b.Width, headerH),
                XStringFormats.Center);

            // Form No box
            var boxW = mm(46);
            var boxH = mm(10);
            var boxX = b.Left + b.Width - boxW - mm(3.5);
            var boxY = b.Y + mm(4);

            b.DrawRoundedRect(boxX, boxY, boxW, boxH, mm(2), strong: true);

            b.Gfx.DrawString("No:", b.FontNo, b.BrushPrimary,
                new XRect(boxX + mm(3), boxY, mm(10), boxH),
                XStringFormats.CenterLeft);

            b.Gfx.DrawString(formNo, b.FontNo, b.BrushText,
                new XRect(boxX + mm(14), boxY, boxW - mm(17), boxH),
                XStringFormats.CenterRight);

            b.Y += headerH + b.Style.GapAfterSection;
        }

        private static void DrawKurumVeTarihler(SinglePagePdfBuilder b, dynamic servis)
        {
            double mm(double v) => XUnit.FromMillimeter(v).Point;

            var secH = b.Style.KurumH;
            b.RequireSpace(secH);

            b.DrawRoundedRect(b.Left, b.Y, b.Width, secH, b.Style.BoxRadius);

            var splitX = b.Left + b.Width * 0.67;
            b.Gfx.DrawLine(b.PenBorder, splitX, b.Y, splitX, b.Y + secH);

            // Left block (tighter)
            var rowY = b.Y + mm(7);
            var lineGap = mm(6);
            var labelOffset = mm(26);

            DrawLabelValue(b, "Kurum:", NullDash(servis.Kurum?.HastaneAdi),
                b.Left + mm(5), rowY, labelOffset,
                maxValueWidth: splitX - (b.Left + mm(5) + labelOffset) - mm(5));
            rowY += lineGap;

            DrawLabelValue(b, "Sorumlu:", NullDash(servis.Kurum?.Yetkili),
                b.Left + mm(5), rowY, labelOffset,
                maxValueWidth: splitX - (b.Left + mm(5) + labelOffset) - mm(5));
            rowY += lineGap;

            // Cihaz + Seri
            var cihazLabelX = b.Left + mm(5);
            var cihazValueX = cihazLabelX + labelOffset;

            var seriLabelX = b.Left + mm(60);
            var seriValueX = b.Left + mm(74);

            b.Gfx.DrawString("Cihaz:", b.FontH, b.BrushMuted, new XPoint(cihazLabelX, rowY));

            var cihazMaxW = Math.Max(mm(10), seriLabelX - cihazValueX - mm(2));
            var cihazValue = FitText(b.Gfx, b.Font, NullDash(servis.Cihaz?.CihazAdi), cihazMaxW);
            b.Gfx.DrawString(cihazValue, b.Font, b.BrushText, new XPoint(cihazValueX, rowY));

            b.Gfx.DrawString("Seri:", b.FontH, b.BrushMuted, new XPoint(seriLabelX, rowY));
            b.Gfx.DrawString(NullDash(servis.Cihaz?.SeriNo), b.Font, b.BrushText, new XPoint(seriValueX, rowY));

            // Right date panel (smaller fonts already)
            var rx = splitX + mm(4);
            var ry = b.Y + mm(8);
            var rightPanelW = (b.Left + b.Width) - rx - mm(4);

            DrawDateTimeRowSafe(b, "Problemin İletildiği:", servis.CagriAlinmaTarih, rx, ry, rightPanelW);
            ry += mm(8);

            DrawDateTimeRowSafe(b, "Müdahale Başlangıç:", servis.CalismaBaslangic, rx, ry, rightPanelW);
            ry += mm(8);

            DrawDateTimeRowSafe(b, "Tam Çözüldü:", servis.CozumTarihi, rx, ry, rightPanelW);

            b.Y += secH + b.Style.GapAfterSection;
        }

        private static void DrawCagriNedeni(SinglePagePdfBuilder b, dynamic servis)
        {
            double mm(double v) => XUnit.FromMillimeter(v).Point;

            var secH = b.Style.CagriH;
            b.RequireSpace(secH);

            b.DrawRoundedRect(b.Left, b.Y, b.Width, secH, b.Style.BoxRadius);
            b.Gfx.DrawString("Çağrı Nedeni", b.FontH, b.BrushPrimary, new XPoint(b.Left + mm(5), b.Y + mm(5.3)));

            var reasons = new[]
            {
                "Arıza","Bakım","Kurulum","Demontaj",
                "Aplikasyon Entegrasyon","Abbott Link","Demo","Deinstall"
            };

            var selectedReason = ResolveCagriNedeni(servis.CagriNedeniId, servis.CagriNedeni?.Ad);

            var cbStartX = b.Left + mm(42);
            var cbStartY = b.Y + mm(3);
            var cbColW = mm(38);
            var cbRowH = mm(5.5);

            for (int i = 0; i < reasons.Length; i++)
            {
                var col = i / 2;
                var row = i % 2;
                var x = cbStartX + col * cbColW;
                var yy = cbStartY + row * cbRowH;

                var isChecked = NormalizeTr(selectedReason) == NormalizeTr(reasons[i]);
                DrawCheckbox(b.Gfx, x, yy, mm(3.6), isChecked, b.PenStrong, b.FontSmall, b.BrushText, reasons[i]);
            }

            b.Y += secH + b.Style.GapAfterSection;
        }

        /// <summary>
        /// Fixed height text box: always fits single page. Overflow -> ellipsis.
        /// </summary>
        private static void DrawTextSectionFixed(SinglePagePdfBuilder b, string title, string text, double boxH)
        {
            double mm(double v) => XUnit.FromMillimeter(v).Point;

            b.RequireSpace(boxH);

            var paddingTop = mm(8.5);
            var paddingLR = mm(5);
            var titleY = mm(5.3);

            var raw = string.IsNullOrWhiteSpace(text) ? "-" : text.Trim();
            var contentW = b.Width - 2 * paddingLR;

            // Wrap
            var lines = WrapText(b.Gfx, b.Font, raw, contentW);
            if (lines.Count == 0) lines.Add("-");

            // Capacity
            var lineH = b.Gfx.MeasureString("Ag", b.Font).Height + 0.6;
            var usableH = boxH - paddingTop - mm(2);
            var maxLines = Math.Max(1, (int)Math.Floor(usableH / lineH));

            var clipped = lines;
            var isClipped = lines.Count > maxLines;
            if (isClipped)
            {
                clipped = lines.Take(maxLines).ToList();
                // last line ellipsis
                clipped[maxLines - 1] = AddEllipsisToFit(b.Gfx, b.Font, clipped[maxLines - 1], contentW);
            }

            b.DrawRoundedRect(b.Left, b.Y, b.Width, boxH, b.Style.BoxRadius);
            b.Gfx.DrawString(title, b.FontH, b.BrushPrimary, new XPoint(b.Left + mm(5), b.Y + titleY));

            var textRect = new XRect(b.Left + paddingLR, b.Y + paddingTop, b.Width - 2 * paddingLR, boxH - paddingTop - mm(2));
            DrawLines(b.Gfx, b.Font, b.BrushText, textRect, clipped, 0, clipped.Count, lineH);

            b.Y += boxH + b.Style.GapAfterSection;
        }

        private static void DrawSureler(SinglePagePdfBuilder b, dynamic servis)
        {
            double mm(double v) => XUnit.FromMillimeter(v).Point;

            var secH = b.Style.SurelerH;
            b.RequireSpace(secH);

            b.DrawRoundedRect(b.Left, b.Y, b.Width, secH, b.Style.BoxRadius);
            b.Gfx.DrawString("Çalışma ve Yolculuk Zamanları", b.FontH, b.BrushPrimary, new XPoint(b.Left + mm(5), b.Y + mm(5.3)));

            var travelMin = (int)((servis.SeyahatDakika ?? 0) + (servis.SeyahatSaat ?? 0) * 60);
            var workMin = (int)((servis.CalismaDakika ?? 0) + (servis.CalismaSaat ?? 0) * 60);
            var totalMin = travelMin + workMin;

            var timeBoxY = b.Y + mm(9);
            var timeBoxH = mm(11.5);
            var timeBoxW = (b.Width - mm(10)) / 3;

            DrawTimeCard(b.Gfx, b.Left + mm(5), timeBoxY, timeBoxW, timeBoxH, "Yolculuk", travelMin, b.PenBorder, b.FontSmall, b.FontH, b.BrushMuted, b.BrushText);
            DrawTimeCard(b.Gfx, b.Left + mm(5) + timeBoxW + mm(1.8), timeBoxY, timeBoxW, timeBoxH, "Onarım", workMin, b.PenBorder, b.FontSmall, b.FontH, b.BrushMuted, b.BrushText);
            DrawTimeCard(b.Gfx, b.Left + mm(5) + 2 * (timeBoxW + mm(1.8)), timeBoxY, timeBoxW, timeBoxH, "Toplam", totalMin, b.PenBorder, b.FontSmall, b.FontH, b.BrushMuted, b.BrushText);

            b.Y += secH + b.Style.GapAfterSection;
        }

        /// <summary>
        /// Fixed height + fixed row count table. Overflow -> "+N satır daha" note.
        /// </summary>
        private static void DrawYedekParcaTableFixed(SinglePagePdfBuilder b, List<YedekParca> parts, double boxH, int maxRows)
        {
            double mm(double v) => XUnit.FromMillimeter(v).Point;

            b.RequireSpace(boxH);

            var titleH = mm(9);
            var headerH = mm(5.5);

            // compute row height from remaining
            var rowsAreaH = boxH - titleH - headerH - mm(5); // padding
            var rowH = Math.Max(mm(4.8), rowsAreaH / Math.Max(1, maxRows));

            // Column ratios
            var col1 = 0.22;
            var col2 = 0.63;
            var col3 = 0.15;

            b.DrawRoundedRect(b.Left, b.Y, b.Width, boxH, b.Style.BoxRadius);
            b.Gfx.DrawString("Yedek Parçalar", b.FontH, b.BrushPrimary, new XPoint(b.Left + mm(5), b.Y + mm(5.3)));

            var tableX = b.Left + mm(5);
            var tableY = b.Y + titleH;
            var tableW = b.Width - mm(10);

            DrawTableHeader(b.Gfx, tableX, tableY, tableW, headerH, b.PenStrong, b.FontSmall, b.BrushMuted,
                ("Parça No", col1), ("Parça Tanımı", col2), ("Miktar", col3));

            var startY = tableY + headerH;

            var take = Math.Min(maxRows, parts.Count);
            for (int r = 0; r < maxRows; r++)
            {
                var ry = startY + r * rowH;
                DrawTableRow(b.Gfx, tableX, ry, tableW, rowH, b.PenBorder);

                dynamic? p = (r < take) ? parts[r] : null;

                var parcaNo = NullDash(SafeGetString(p, "ParcaNo", "ParcaKodu", "Kod"));
                var ad = NullDash(SafeGetString(p, "Ad", "ParcaAdi", "ParcaTanimi", "Tanim"));
                var adet = SafeGetInt(p, "Adet", "Miktar", "Qty");

                // fit cell content
                DrawCellTextFit(b.Gfx, tableX, ry, tableW * col1, rowH, parcaNo, b.FontSmall, b.BrushText, alignRight: false);
                DrawCellTextFit(b.Gfx, tableX + tableW * col1, ry, tableW * col2, rowH, ad, b.FontSmall, b.BrushText, alignRight: false);
                DrawCellTextFit(b.Gfx, tableX + tableW * (col1 + col2), ry, tableW * col3, rowH,
                    p != null ? adet.ToString() : "-", b.FontSmall, b.BrushText, alignRight: true);
            }

            // overflow note
            var extra = parts.Count - maxRows;
            if (extra > 0)
            {
                b.Gfx.DrawString($"+{extra} satır daha…", b.FontTiny, b.BrushMuted,
                    new XRect(b.Left + mm(5), b.Y + boxH - mm(5.2), b.Width - mm(10), mm(4)),
                    XStringFormats.CenterRight);
            }

            b.Y += boxH + b.Style.GapAfterSection;
        }

        private static void DrawSignatures(SinglePagePdfBuilder b, dynamic servis)
        {
            double mm(double v) => XUnit.FromMillimeter(v).Point;

            var secH = b.Style.ImzaH;
            b.RequireSpace(secH);

            b.DrawRoundedRect(b.Left, b.Y, b.Width, secH, b.Style.BoxRadius);

            var midX = b.Left + b.Width / 2;
            b.Gfx.DrawLine(b.PenBorder, midX, b.Y, midX, b.Y + secH);

            var technician = GetTechnicianName(servis);

            var labPersonelAdi = SafeGetString(servis, "LabPersonelAdi", "LabPersonelAdı", "LabPersonel");
            var customer = NullDash(labPersonelAdi ?? servis.Kurum?.Yetkili);

            b.Gfx.DrawString("Servisi Yapan (İsim / İmza)", b.FontH, b.BrushMuted, new XPoint(b.Left + mm(5), b.Y + mm(6)));
            b.Gfx.DrawString(technician, b.Font, b.BrushText, new XPoint(b.Left + mm(5), b.Y + mm(12)));

            b.Gfx.DrawString("Müşteri / Kurum Yetkilisi (İsim / İmza)", b.FontH, b.BrushMuted, new XPoint(midX + mm(5), b.Y + mm(6)));
            b.Gfx.DrawString(customer, b.Font, b.BrushText, new XPoint(midX + mm(5), b.Y + mm(12)));

            b.Y += secH + b.Style.GapAfterSection;
        }

        // ==========================================================
        // Helpers (layout / text)
        // ==========================================================

        private static string NullDash(string? s) => string.IsNullOrWhiteSpace(s) ? "-" : s.Trim();

        private static string GetTechnicianName(dynamic servis)
        {
            try
            {
                if (servis.Personel != null)
                    return $"{servis.Personel.Isim} {servis.Personel.Soyisim}".Trim();
            }
            catch { }

            try
            {
                if (servis.KaydiYapan != null)
                    return $"{servis.KaydiYapan.Isim} {servis.KaydiYapan.Soyisim}".Trim();
            }
            catch { }

            return "-";
        }

        private static string GetFormNoSuffix(string? formNo, int fallbackId)
        {
            var src = string.IsNullOrWhiteSpace(formNo) ? fallbackId.ToString() : formNo.Trim();
            var m = Regex.Match(src, @"(\d+)\s*$");
            if (!m.Success) return fallbackId.ToString();

            var digits = m.Groups[1].Value.TrimStart('0');
            return string.IsNullOrEmpty(digits) ? "0" : digits;
        }

        private static void DrawImageFit(XGraphics gfx, XImage img, double x, double y, double maxW, double maxH)
        {
            var iw = img.PixelWidth;
            var ih = img.PixelHeight;

            if (iw <= 0 || ih <= 0)
            {
                gfx.DrawImage(img, x, y, maxW, maxH);
                return;
            }

            var scale = Math.Min(maxW / iw, maxH / ih);
            var w = iw * scale;
            var h = ih * scale;

            var dy = y + (maxH - h) / 2.0;
            gfx.DrawImage(img, x, dy, w, h);
        }

        private static string FitText(XGraphics gfx, XFont font, string text, double maxWidth)
        {
            if (string.IsNullOrWhiteSpace(text)) return "-";
            text = text.Trim();

            if (gfx.MeasureString(text, font).Width <= maxWidth) return text;

            const string ell = "…";
            if (gfx.MeasureString(ell, font).Width > maxWidth) return "";

            var lo = 0;
            var hi = text.Length;

            while (lo < hi)
            {
                var mid = (lo + hi) / 2;
                var candidate = text.Substring(0, mid).TrimEnd() + ell;
                if (gfx.MeasureString(candidate, font).Width <= maxWidth)
                    lo = mid + 1;
                else
                    hi = mid;
            }

            var len = Math.Max(0, lo - 1);
            return text.Substring(0, len).TrimEnd() + ell;
        }

        private static string AddEllipsisToFit(XGraphics gfx, XFont font, string text, double maxWidth)
        {
            if (string.IsNullOrWhiteSpace(text)) return "…";
            text = text.Trim();
            if (gfx.MeasureString(text, font).Width <= maxWidth) return text;

            const string ell = "…";
            var baseText = text;

            while (baseText.Length > 0)
            {
                var candidate = baseText.TrimEnd() + ell;
                if (gfx.MeasureString(candidate, font).Width <= maxWidth)
                    return candidate;

                baseText = baseText.Substring(0, baseText.Length - 1);
            }

            return ell;
        }

        private static void DrawLabelValue(SinglePagePdfBuilder b, string label, string value, double x, double y, double valueXOffset, double maxValueWidth)
        {
            b.Gfx.DrawString(label, b.FontH, b.BrushMuted, new XPoint(x, y));
            var safeValue = FitText(b.Gfx, b.Font, value, maxValueWidth);
            b.Gfx.DrawString(safeValue, b.Font, b.BrushText, new XPoint(x + valueXOffset, y));
        }

        private static void DrawDateTimeRowSafe(SinglePagePdfBuilder b, string label, DateTime? dt, double x, double y, double rowW)
        {
            double mm(double v) => XUnit.FromMillimeter(v).Point;

            var h = mm(5.6);
            var baseline = y - mm(3.1);
            var gap = mm(1.6);
            var rightInset = mm(3.2);

            var labelW = mm(36);

            // Sağ taraf tek alan: "24.02.2026 14:35"
            var valueW = Math.Max(mm(30), rowW - labelW - gap - rightInset);

            var valueStr = dt.HasValue ? dt.Value.ToString("dd.MM.yyyy HH:mm") : "-";

            var labelSafe = FitText(b.Gfx, b.FontH, label, labelW);
            var valueSafe = FitText(b.Gfx, b.FontSmall, valueStr, valueW);

            b.Gfx.DrawString(labelSafe, b.FontH, b.BrushMuted,
                new XRect(x, baseline, labelW, h),
                XStringFormats.CenterLeft);

            var valueX = x + labelW + gap;

            b.Gfx.DrawString(valueSafe, b.FontSmall, b.BrushText,
                new XRect(valueX, baseline, valueW, h),
                XStringFormats.CenterLeft);
        }

        private static void DrawCheckbox(XGraphics gfx, double x, double y, double size, bool isChecked, XPen pen, XFont font, XBrush textBrush, string label)
        {
            gfx.DrawRectangle(pen, x, y, size, size);

            if (isChecked)
            {
                var p = new XPen(XColors.Black, 1.2);
                gfx.DrawLine(p, x + 0.9, y + size * 0.55, x + size * 0.40, y + size - 0.8);
                gfx.DrawLine(p, x + size * 0.35, y + size - 0.8, x + size - 0.8, y + 0.9);
            }

            gfx.DrawString(label, font, textBrush, new XPoint(x + size + 3.2, y + size - 0.4));
        }

        private static void DrawTimeCard(XGraphics gfx, double x, double y, double w, double h, string title, int minutes, XPen pen, XFont titleFont, XFont valueFont, XBrush titleBrush, XBrush valueBrush)
        {
            gfx.DrawRoundedRectangle(pen, XBrushes.White, new XRect(x, y, w, h), new XSize(6, 6));
            gfx.DrawString(title, titleFont, titleBrush, new XPoint(x + 7, y + h - 3.6));

            var hh = minutes / 60;
            var mm2 = minutes % 60;
            var val = $"{hh:D2}:{mm2:D2}";

            gfx.DrawString(val, valueFont, valueBrush,
                new XRect(x, y, w - 7, h),
                XStringFormats.CenterRight);
        }

        private static void DrawTableHeader(XGraphics gfx, double x, double y, double w, double h, XPen pen, XFont font, XBrush brush,
            params (string title, double ratio)[] cols)
        {
            gfx.DrawRectangle(pen, x, y, w, h);

            double cx = x;
            for (int i = 0; i < cols.Length; i++)
            {
                var colW = w * cols[i].ratio;
                if (i > 0) gfx.DrawLine(pen, cx, y, cx, y + h);

                gfx.DrawString(cols[i].title, font, brush,
                    new XRect(cx + 2.6, y + 0.8, colW - 5.2, h),
                    XStringFormats.CenterLeft);

                cx += colW;
            }
        }

        private static void DrawTableRow(XGraphics gfx, double x, double y, double w, double h, XPen pen)
        {
            gfx.DrawRectangle(pen, x, y, w, h);
            gfx.DrawLine(pen, x + w * 0.22, y, x + w * 0.22, y + h);
            gfx.DrawLine(pen, x + w * (0.22 + 0.63), y, x + w * (0.22 + 0.63), y + h);
        }

        private static void DrawCellTextFit(XGraphics gfx, double x, double y, double w, double h, string text, XFont font, XBrush brush, bool alignRight)
        {
            var pad = XUnit.FromMillimeter(1.0).Point;
            var rect = new XRect(x + pad, y + 0.6, w - 2 * pad, h - 1.2);

            var maxW = rect.Width;
            var safe = FitText(gfx, font, string.IsNullOrWhiteSpace(text) ? "-" : text, maxW);

            gfx.DrawString(safe, font, brush, rect,
                alignRight ? XStringFormats.CenterRight : XStringFormats.CenterLeft);
        }

        private static string ResolveCagriNedeni(int? cagriNedeniId, string? cagriAdi)
        {
            var idMap = new Dictionary<int, string>
            {
                { 2, "Arıza" },
                { 3, "Bakım" },
                { 4, "Kurulum" },
                { 5, "Demontaj" },
                { 6, "Aplikasyon Entegrasyon" },
                { 7, "Abbott Link" },
                { 8, "Demo" },
                { 9, "Deinstall" },
            };

            if (cagriNedeniId.HasValue && idMap.TryGetValue(cagriNedeniId.Value, out var byId))
                return byId;

            var ad = (cagriAdi ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ad))
                return "Diğer";

            var norm = NormalizeTr(ad);

            // Metinle yakalama (ID yoksa)
            if (norm.Contains("ariza")) return "Arıza";
            if (norm.Contains("bakim")) return "Bakım";
            if (norm.Contains("kurulum")) return "Kurulum";
            if (norm.Contains("demontaj")) return "Demontaj";
            if (norm.Contains("aplikasyon")) return "Aplikasyon Entegrasyon";
            if (norm.Contains("abbott")) return "Abbott Link";
            if (norm.Contains("demo")) return "Demo";
            if (norm.Contains("deinstall")) return "Deinstall";

            return "Diğer";
        }

        private static string NormalizeTr(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";

            s = Regex.Replace(s.Trim(), @"\s+", " ").ToLowerInvariant();

            s = s.Replace('ı', 'i')
                 .Replace('ş', 's')
                 .Replace('ğ', 'g')
                 .Replace('ü', 'u')
                 .Replace('ö', 'o')
                 .Replace('ç', 'c');

            s = Regex.Replace(s, @"[^\p{L}\p{N}\s]", "");

            return s;
        }

        private static List<string> WrapText(XGraphics gfx, XFont font, string text, double maxWidth)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(text)) return result;

            var raw = text.Replace("\r", "");
            var paragraphs = raw.Split('\n');

            foreach (var p in paragraphs)
            {
                var words = p.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var line = "";

                foreach (var w in words)
                {
                    var candidate = string.IsNullOrEmpty(line) ? w : (line + " " + w);
                    if (gfx.MeasureString(candidate, font).Width <= maxWidth)
                    {
                        line = candidate;
                        continue;
                    }

                    if (string.IsNullOrEmpty(line))
                    {
                        var broken = BreakLongWord(gfx, font, w, maxWidth);
                        result.AddRange(broken);
                        line = "";
                    }
                    else
                    {
                        result.Add(line);
                        line = w;
                    }
                }

                if (!string.IsNullOrEmpty(line))
                    result.Add(line);
            }

            return result.Where(x => x != null).ToList();
        }

        private static List<string> BreakLongWord(XGraphics gfx, XFont font, string word, double maxWidth)
        {
            var lines = new List<string>();
            if (string.IsNullOrEmpty(word)) return lines;

            int start = 0;
            while (start < word.Length)
            {
                int len = 1;
                int best = 1;

                while (start + len <= word.Length)
                {
                    var part = word.Substring(start, len);
                    if (gfx.MeasureString(part, font).Width <= maxWidth)
                    {
                        best = len;
                        len++;
                    }
                    else break;
                }

                lines.Add(word.Substring(start, best));
                start += best;
            }
            return lines;
        }

        private static void DrawLines(XGraphics gfx, XFont font, XBrush brush, XRect rect, List<string> lines, int startIndex, int take, double lineH)
        {
            for (int i = 0; i < take; i++)
            {
                var y = rect.Y + i * lineH;
                gfx.DrawString(lines[startIndex + i], font, brush,
                    new XRect(rect.X, y, rect.Width, lineH),
                    XStringFormats.TopLeft);
            }
        }

        // ==========================================================
        // Safe reflection-based getters
        // ==========================================================

        private static string? SafeGetString(dynamic? obj, params string[] names)
        {
            if (obj == null) return null;
            var t = obj.GetType();

            foreach (var n in names)
            {
                var p = t.GetProperty(n);
                if (p == null) continue;
                var val = p.GetValue(obj);
                if (val == null) continue;
                return val.ToString();
            }
            return null;
        }

        private static int SafeGetInt(dynamic? obj, params string[] names)
        {
            if (obj == null) return 0;
            var t = obj.GetType();

            foreach (var n in names)
            {
                var p = t.GetProperty(n);
                if (p == null) continue;
                var val = p.GetValue(obj);
                if (val == null) continue;

                if (val is int i) return i;
                var s = val.ToString();
                if (!string.IsNullOrWhiteSpace(s))
                {
                    int parsed;
                    if (int.TryParse(s, out parsed))
                        return parsed;
                }
            }
            return 0;
        }

        // ==========================================================
        // Font resolver bootstrap
        // ==========================================================

        private static void TryConfigureFontResolver(string webRootPath)
        {
            if (CustomFontResolver.IsReady) return;

            var fontsDir = Path.Combine(webRootPath, "fonts");
            var regularPath = Path.Combine(fontsDir, "DejaVuSans.ttf");
            var boldPath = Path.Combine(fontsDir, "DejaVuSans-Bold.ttf");

            if (!File.Exists(regularPath) || !File.Exists(boldPath))
                return;

            GlobalFontSettings.FontResolver = new CustomFontResolver(regularPath, boldPath);
        }
    }

    // ==========================================================
    // Layout Style
    // ==========================================================
    internal sealed class LayoutStyle
    {
        public double MarginL, MarginR, MarginT, MarginB;
        public double GapAfterSection;
        public double BoxRadius;

        public double HeaderH, KurumH, CagriH, SurelerH, ImzaH;

        public double ProblemBoxH;
        public double YapilanBoxH;
        public double PartsBoxH;
        public int PartsMaxRows;

        public double TitleSize, HSize, BaseSize, SmallSize, TinySize, NoSize;
    }

    // ==========================================================
    // PdfSharpCore Custom Font Resolver (DejaVu Sans)
    // ==========================================================
    public class CustomFontResolver : IFontResolver
    {
        private readonly byte[] _regular;
        private readonly byte[] _bold;

        public static bool IsReady { get; private set; }
        public string DefaultFontName => "DejaVu Sans";

        public CustomFontResolver(string regularPath, string boldPath)
        {
            _regular = File.ReadAllBytes(regularPath);
            _bold = File.ReadAllBytes(boldPath);
            IsReady = true;
        }

        public byte[] GetFont(string faceName)
        {
            return faceName switch
            {
                "DejaVuSans#Regular" => _regular,
                "DejaVuSans#Bold" => _bold,
                _ => _regular
            };
        }

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (familyName.Equals("DejaVu Sans", StringComparison.OrdinalIgnoreCase) ||
                familyName.Equals("DejaVuSans", StringComparison.OrdinalIgnoreCase))
            {
                return isBold
                    ? new FontResolverInfo("DejaVuSans#Bold")
                    : new FontResolverInfo("DejaVuSans#Regular");
            }

            return isBold
                ? new FontResolverInfo("DejaVuSans#Bold")
                : new FontResolverInfo("DejaVuSans#Regular");
        }
    }

    // ==========================================================
    // Single Page Builder (NO pagination)
    // ==========================================================
    internal sealed class SinglePagePdfBuilder
    {
        public PdfDocument Doc { get; }
        public PdfPage Page { get; }
        public XGraphics Gfx { get; }

        public LayoutStyle Style { get; }

        public double Left { get; }
        public double Top { get; }
        public double Right { get; }
        public double Bottom { get; }

        public double Width { get; }
        public double Height { get; }

        public double Y { get; set; }

        public XPen PenBorder { get; }
        public XPen PenStrong { get; }

        public XBrush BrushText { get; }
        public XBrush BrushMuted { get; }
        public XBrush BrushPrimary { get; }

        public XFont FontTitle { get; }
        public XFont FontH { get; }
        public XFont Font { get; }
        public XFont FontSmall { get; }
        public XFont FontTiny { get; }
        public XFont FontNo { get; }

        public SinglePagePdfBuilder(
            PdfDocument doc,
            LayoutStyle style,
            XPen penBorder, XPen penStrong,
            XBrush brushText, XBrush brushMuted, XBrush brushPrimary,
            XFont fontTitle, XFont fontH, XFont font, XFont fontSmall, XFont fontTiny, XFont fontNo)
        {
            Doc = doc;
            Style = style;

            Left = style.MarginL;
            Top = style.MarginT;
            Right = style.MarginR;
            Bottom = style.MarginB;

            PenBorder = penBorder;
            PenStrong = penStrong;

            BrushText = brushText;
            BrushMuted = brushMuted;
            BrushPrimary = brushPrimary;

            FontTitle = fontTitle;
            FontH = fontH;
            Font = font;
            FontSmall = fontSmall;
            FontTiny = fontTiny;
            FontNo = fontNo;

            Page = Doc.AddPage();
            Page.Width = XUnit.FromMillimeter(210);
            Page.Height = XUnit.FromMillimeter(297);

            Width = Page.Width.Point - Left - Right;
            Height = Page.Height.Point - Top - Bottom;

            Gfx = XGraphics.FromPdfPage(Page);

            Y = Top;
        }

        public double RemainingHeight => (Page.Height.Point - Bottom) - Y;

        /// <summary>
        /// Single-page guarantee: if a section cannot fit, we still draw it
        /// but clamp Y to bottom (prevents exceptions). In practice, fixed boxes prevent overflow.
        /// </summary>
        public void RequireSpace(double neededHeight)
        {
            // If you want hard safety, you can shrink here or throw.
            // Current design: fixed sections should always fit.
            if (RemainingHeight < neededHeight)
            {
                // clamp drawing start to the last possible position (avoid negative)
                Y = Math.Max(Y, (Page.Height.Point - Bottom) - neededHeight);
            }
        }

        public void DrawRoundedRect(double x, double y, double w, double h, double r, bool strong = false)
        {
            var rect = new XRect(x, y, w, h);
            Gfx.DrawRoundedRectangle(strong ? PenStrong : PenBorder, XBrushes.White, rect, new XSize(r, r));
        }

        public void DrawFooter(string text)
        {
            double mm(double v) => XUnit.FromMillimeter(v).Point;

            Gfx.DrawString(text, FontTiny, BrushMuted,
                new XRect(Left, Page.Height.Point - mm(9), Width, mm(5)),
                XStringFormats.Center);
        }
    }
}