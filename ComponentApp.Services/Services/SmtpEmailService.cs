// ComponentApp.Services/Services/SmtpEmailService.cs
using ComponentApp.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace ComponentApp.Services.Services
{
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public SmtpEmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendAsync(string to, string subject, string htmlBody)
        {
            var smtp = _config["Email:SmtpHost"] ?? "mail.ozemmedikal.com";
            var port = int.Parse(_config["Email:SmtpPort"] ?? "587");
            var user = _config["Email:Username"] ?? "mrp.mail@ozemmedikal.com";
            var pass = _config["Email:Password"] ?? "";
            var from = _config["Email:From"] ?? "mrp.mail@ozemmedikal.com";
            var fromName = _config["Email:FromName"] ?? "OZEM Teknik Servis";
            var enableSsl = bool.Parse(_config["Email:EnableSsl"] ?? "false");

            using var client = new SmtpClient(smtp, port)
            {
                Credentials = new NetworkCredential(user, pass),
                EnableSsl = enableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 15000
            };

            var msg = new MailMessage
            {
                From = new MailAddress(from, fromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            msg.To.Add(to);

            await client.SendMailAsync(msg);
        }

        public async Task SendGorevEtiketAsync(
            string toEmail,
            string toName,
            string gorevBaslik,
            string etiketleyenAd,
            DateTime baslangic,
            DateTime? sonTarih,
            string? aciklama,
            int gorevId)
        {
            var appUrl = _config["AppUrl"] ?? "https://teknik.ozemmedikal.com";
            var gorevUrl = $"{appUrl}/Dashboard/Index?openTaskId={gorevId}";
            var subject = $"[OZEM] Gorevde etiketlendiniz: {gorevBaslik}";
            var html = BuildGorevTemplate(toName, gorevBaslik, etiketleyenAd,
                                              baslangic, sonTarih, aciklama, gorevUrl);
            await SendAsync(toEmail, subject, html);
        }

        private static string BuildGorevTemplate(
            string toName,
            string gorevBaslik,
            string etiketleyenAd,
            DateTime baslangic,
            DateTime? sonTarih,
            string? aciklama,
            string gorevUrl)
        {
            var sonTarihRow = sonTarih.HasValue
                ? $@"<tr>
                    <td style=""padding:8px 12px 8px 0;font-size:13px;color:#6b7280;white-space:nowrap;vertical-align:top"">&#128197; Son Tarih</td>
                    <td style=""padding:8px 0;font-size:13px;font-weight:700;color:#dc2626"">{sonTarih.Value:dd.MM.yyyy}</td>
                  </tr>"
                : "";

            var aciklamaBlock = !string.IsNullOrWhiteSpace(aciklama)
                ? $@"<tr>
                    <td colspan=""2"" style=""padding:14px 0 0"">
                        <div style=""font-size:11px;font-weight:700;text-transform:uppercase;letter-spacing:1px;color:#9ca3af;margin-bottom:8px"">ACIKLAMA</div>
                        <div style=""background:#f3f4f6;border-radius:8px;padding:12px 16px;font-size:13px;color:#374151;line-height:1.6;border-left:3px solid #3b5bdb"">{aciklama}</div>
                    </td>
                  </tr>"
                : "";

            return $@"<!DOCTYPE html>
<html lang=""tr"" xmlns=""http://www.w3.org/1999/xhtml"" xmlns:v=""urn:schemas-microsoft-com:vml"" xmlns:o=""urn:schemas-microsoft-com:office:office"">
<head>
<meta charset=""UTF-8"">
<meta name=""viewport"" content=""width=device-width,initial-scale=1"">
<meta name=""x-apple-disable-message-reformatting"">
<meta name=""color-scheme"" content=""light dark"">
<meta name=""supported-color-schemes"" content=""light dark"">
<!--[if !mso]><!-->
<meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">
<!--<![endif]-->
<!--[if mso]>
<noscript><xml><o:OfficeDocumentSettings><o:AllowPNG/><o:PixelsPerInch>96</o:PixelsPerInch></o:OfficeDocumentSettings></xml></noscript>
<![endif]-->
<title>Gorevde Etiketlendiniz</title>
<style type=""text/css"">
  @media (prefers-color-scheme: dark) {{
    .dm-bg     {{ background-color:#1a1a2e !important; }}
    .dm-card   {{ background-color:#16213e !important; border-color:#0f3460 !important; }}
    .dm-footer {{ background-color:#0f3460 !important; border-color:#1a1a2e !important; }}
    .dm-text   {{ color:#e2e8f0 !important; }}
    .dm-muted  {{ color:#94a3b8 !important; }}
    .dm-box    {{ background-color:#0f3460 !important; border-color:#1e4080 !important; }}
    .dm-acik   {{ background-color:#1e4080 !important; color:#e2e8f0 !important; }}
    .dm-title  {{ color:#f1f5f9 !important; }}
  }}
</style>
</head>
<body class=""dm-bg"" style=""margin:0;padding:0;background-color:#f1f5f9;-webkit-text-size-adjust:100%;mso-line-height-rule:exactly"">

<!--[if mso | IE]><table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" style=""width:600px"" width=""600""><tr><td style=""line-height:0px;font-size:0px;mso-line-height-rule:exactly""><![endif]-->

<div style=""max-width:600px;margin:0 auto;padding:24px 16px"">
<table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" style=""width:100%;max-width:600px"" width=""600"">

  <!-- ══ HEADER ══ -->
  <tr>
    <td style=""padding:0"">
      <!--[if mso]>
      <v:rect xmlns:v=""urn:schemas-microsoft-com:vml"" fill=""true"" stroke=""false"" style=""width:600px;height:80px"">
        <v:fill type=""gradient"" color=""#3b5bdb"" color2=""#4c6ef5"" angle=""135""/>
        <v:textbox inset=""0,0,0,0"">
      <![endif]-->
      <div style=""background:linear-gradient(135deg,#3b5bdb,#4c6ef5);border-radius:16px 16px 0 0;padding:24px 28px"">
        <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"">
          <tr>
            <td style=""vertical-align:middle"">
              <div style=""font-size:26px;font-weight:900;color:#ffffff;letter-spacing:-1px;font-family:Arial,sans-serif;line-height:1"">OZEM</div>
              <div style=""font-size:12px;color:rgba(255,255,255,0.7);margin-top:3px;font-family:Arial,sans-serif"">Teknik Servis Yonetim Sistemi</div>
            </td>
            <td align=""right"" style=""vertical-align:middle"">
              <table border=""0"" cellpadding=""0"" cellspacing=""0"">
                <tr>
                  <td style=""background:rgba(255,255,255,0.2);border:1px solid rgba(255,255,255,0.3);border-radius:8px;padding:7px 14px"">
                    <span style=""font-size:12px;color:#ffffff;font-weight:700;font-family:Arial,sans-serif"">Gorev Bildirimi</span>
                  </td>
                </tr>
              </table>
            </td>
          </tr>
        </table>
      </div>
      <!--[if mso]></v:textbox></v:rect><![endif]-->
    </td>
  </tr>

  <!-- ══ BODY ══ -->
  <tr>
    <td class=""dm-card"" style=""background:#ffffff;border:1px solid #e2e8f0;border-top:none;padding:32px 28px"">

      <!-- Selamlama -->
      <p class=""dm-muted"" style=""margin:0 0 4px;font-size:13px;color:#6b7280;font-family:Arial,sans-serif"">Merhaba,</p>
      <p class=""dm-title"" style=""margin:0 0 20px;font-size:17px;font-weight:800;color:#111827;font-family:Arial,sans-serif"">{toName}</p>

      <!-- Açıklama satırı -->
      <table border=""0"" cellpadding=""0"" cellspacing=""0"" style=""margin-bottom:24px"">
        <tr>
          <td>
            <table border=""0"" cellpadding=""0"" cellspacing=""0"">
              <tr>
                <td style=""background:#ede9fe;border-radius:6px;padding:4px 10px"">
                  <span style=""font-size:13px;font-weight:700;color:#3b5bdb;font-family:Arial,sans-serif"">{etiketleyenAd}</span>
                </td>
                <td style=""padding:0 6px"">
                  <span class=""dm-muted"" style=""font-size:13px;color:#4b5563;font-family:Arial,sans-serif"">sizi bir gorevde etiketledi.</span>
                </td>
              </tr>
            </table>
          </td>
        </tr>
      </table>

      <!-- Görev Kutusu -->
      <table class=""dm-box"" border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""background:#f8fafc;border:1px solid #e2e8f0;border-left:4px solid #3b5bdb;border-radius:10px;margin-bottom:28px"">
        <tr>
          <td style=""padding:20px 22px"">
            <div class=""dm-title"" style=""font-size:18px;font-weight:900;color:#111827;margin-bottom:16px;font-family:Arial,sans-serif;line-height:1.3"">{gorevBaslik}</div>
            <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"">
              <tr>
                <td class=""dm-muted"" style=""padding:7px 12px 7px 0;font-size:13px;color:#6b7280;white-space:nowrap;vertical-align:top;font-family:Arial,sans-serif"">Etiketleyen</td>
                <td class=""dm-text"" style=""padding:7px 0;font-size:13px;font-weight:600;color:#1f2937;font-family:Arial,sans-serif"">{etiketleyenAd}</td>
              </tr>
              <tr>
                <td class=""dm-muted"" style=""padding:7px 12px 7px 0;font-size:13px;color:#6b7280;white-space:nowrap;vertical-align:top;font-family:Arial,sans-serif"">Baslangic</td>
                <td class=""dm-text"" style=""padding:7px 0;font-size:13px;font-weight:600;color:#1f2937;font-family:Arial,sans-serif"">{baslangic:dd.MM.yyyy HH:mm}</td>
              </tr>
              {sonTarihRow}
              {aciklamaBlock}
            </table>
          </td>
        </tr>
      </table>

      <!-- CTA Butonu — VML fallback for Outlook -->
      <div style=""text-align:center;margin-bottom:24px"">
        <!--[if mso]>
        <v:roundrect xmlns:v=""urn:schemas-microsoft-com:vml"" xmlns:w=""urn:schemas-microsoft-com:office:word"" href=""{gorevUrl}"" style=""height:48px;v-text-anchor:middle;width:220px"" arcsize=""20%"" stroke=""f"" fillcolor=""#3b5bdb"">
          <w:anchorlock/>
          <center style=""color:#ffffff;font-family:Arial,sans-serif;font-size:15px;font-weight:700"">Goreve Git &rarr;</center>
        </v:roundrect>
        <![endif]-->
        <!--[if !mso]><!-->
        <a href=""{gorevUrl}"" style=""display:inline-block;background:#3b5bdb;color:#ffffff;text-decoration:none;font-size:15px;font-weight:700;padding:14px 40px;border-radius:10px;font-family:Arial,sans-serif;mso-hide:all"">Goreve Git &rarr;</a>
        <!--<![endif]-->
      </div>

      <!-- Link fallback -->
      <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"">
        <tr>
          <td style=""border-top:1px solid #e5e7eb;padding-top:16px;text-align:center"">
            <p class=""dm-muted"" style=""margin:0 0 6px;font-size:12px;color:#9ca3af;font-family:Arial,sans-serif"">Butona tiklalamiyorsaniz bu baglantıyi kullanin:</p>
            <a href=""{gorevUrl}"" style=""font-size:11px;color:#3b5bdb;word-break:break-all;font-family:Arial,sans-serif"">{gorevUrl}</a>
          </td>
        </tr>
      </table>

    </td>
  </tr>

  <!-- ══ FOOTER ══ -->
  <tr>
    <td class=""dm-footer"" style=""background:#f8fafc;border-radius:0 0 16px 16px;padding:16px 28px;border:1px solid #e2e8f0;border-top:none"">
      <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"">
        <tr>
          <td>
            <p class=""dm-muted"" style=""margin:0;font-size:11px;color:#9ca3af;line-height:1.5;font-family:Arial,sans-serif"">
              Bu e-posta OZEM Teknik Servis sistemi tarafından otomatik gonderilmistir.<br>
              {DateTime.Now:dd.MM.yyyy HH:mm}
            </p>
          </td>
          <td align=""right"" style=""vertical-align:middle"">
            <a href=""https://teknik.ozemmedikal.com"" style=""font-size:11px;color:#3b5bdb;text-decoration:none;font-weight:600;font-family:Arial,sans-serif"">teknik.ozemmedikal.com</a>
          </td>
        </tr>
      </table>
    </td>
  </tr>

</table>
</div>

<!--[if mso | IE]></td></tr></table><![endif]-->

</body>
</html>";
        }



        public async Task SendKargoGecikmeAsync(
            string toEmail,
            string toName,
            string parcaAdi,
            string parcaNo,
            string hastaneAdi,
            int adet,
            DateTime istekTarihi,
            int gecikenGunSayisi,
            string? kargoAdi,
            string? cmsTicketNo,
            int istekId)
        {
            var appUrl = _config["AppUrl"] ?? "https://teknik.ozemmedikal.com";
            var istekUrl = $"{appUrl}/Istek/Index?highlightId={istekId}";

            var subject = $"[OZEM] Kargo Gecikmesi Uyarisi: {parcaAdi} ({gecikenGunSayisi} gun)";
            var html = BuildKargoGecikmeTemplate(
                toName, parcaAdi, parcaNo, hastaneAdi, adet,
                istekTarihi, gecikenGunSayisi, kargoAdi, cmsTicketNo, istekUrl);

            await SendAsync(toEmail, subject, html);
        }

        private static string BuildKargoGecikmeTemplate(
            string toName,
            string parcaAdi,
            string parcaNo,
            string hastaneAdi,
            int adet,
            DateTime istekTarihi,
            int gecikenGunSayisi,
            string? kargoAdi,
            string? cmsTicketNo,
            string istekUrl)
        {
            var kargoRow = !string.IsNullOrWhiteSpace(kargoAdi)
                ? $@"<tr>
                <td style=""padding:7px 12px 7px 0;font-size:13px;color:#6b7280;white-space:nowrap;vertical-align:top;font-family:Arial,sans-serif"">Kargo Firmasi</td>
                <td style=""padding:7px 0;font-size:13px;font-weight:600;color:#1f2937;font-family:Arial,sans-serif"">{kargoAdi}</td>
             </tr>"
                : "";

            var ticketRow = !string.IsNullOrWhiteSpace(cmsTicketNo)
                ? $@"<tr>
                <td style=""padding:7px 12px 7px 0;font-size:13px;color:#6b7280;white-space:nowrap;vertical-align:top;font-family:Arial,sans-serif"">CMS Ticket No</td>
                <td style=""padding:7px 0;font-size:13px;font-weight:600;color:#1f2937;font-family:Arial,sans-serif"">{cmsTicketNo}</td>
             </tr>"
                : "";

            return $@"<!DOCTYPE html>
<html lang=""tr"" xmlns=""http://www.w3.org/1999/xhtml"">
<head>
<meta charset=""UTF-8"">
<meta name=""viewport"" content=""width=device-width,initial-scale=1"">
<meta name=""color-scheme"" content=""light dark"">
<meta name=""supported-color-schemes"" content=""light dark"">
<title>Kargo Gecikmesi</title>
<style type=""text/css"">
  @media (prefers-color-scheme: dark) {{
    .dm-bg     {{ background-color:#1a1a2e !important; }}
    .dm-card   {{ background-color:#16213e !important; border-color:#0f3460 !important; }}
    .dm-footer {{ background-color:#0f3460 !important; border-color:#1a1a2e !important; }}
    .dm-text   {{ color:#e2e8f0 !important; }}
    .dm-muted  {{ color:#94a3b8 !important; }}
    .dm-box    {{ background-color:#0f3460 !important; border-color:#7c2d12 !important; }}
    .dm-title  {{ color:#f1f5f9 !important; }}
  }}
</style>
</head>
<body class=""dm-bg"" style=""margin:0;padding:0;background-color:#f1f5f9;-webkit-text-size-adjust:100%"">
<div style=""max-width:600px;margin:0 auto;padding:24px 16px"">
<table align=""center"" border=""0"" cellpadding=""0"" cellspacing=""0"" style=""width:100%;max-width:600px"" width=""600"">
 
  <!-- HEADER -->
  <tr><td>
    <div style=""background:linear-gradient(135deg,#e03131,#f03e3e);border-radius:16px 16px 0 0;padding:24px 28px"">
      <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%""><tr>
        <td>
          <div style=""font-size:26px;font-weight:900;color:#ffffff;letter-spacing:-1px;font-family:Arial,sans-serif;line-height:1"">OZEM</div>
          <div style=""font-size:12px;color:rgba(255,255,255,0.7);margin-top:3px;font-family:Arial,sans-serif"">Teknik Servis Yonetim Sistemi</div>
        </td>
        <td align=""right"" style=""vertical-align:middle"">
          <table border=""0"" cellpadding=""0"" cellspacing=""0""><tr>
            <td style=""background:rgba(255,255,255,0.2);border:1px solid rgba(255,255,255,0.3);border-radius:8px;padding:7px 14px"">
              <span style=""font-size:12px;color:#ffffff;font-weight:700;font-family:Arial,sans-serif"">Kargo Uyarisi</span>
            </td>
          </tr></table>
        </td>
      </tr></table>
    </div>
  </td></tr>
 
  <!-- BODY -->
  <tr><td class=""dm-card"" style=""background:#ffffff;border:1px solid #e2e8f0;border-top:none;padding:32px 28px"">
 
    <p class=""dm-muted"" style=""margin:0 0 4px;font-size:13px;color:#6b7280;font-family:Arial,sans-serif"">Merhaba,</p>
    <p class=""dm-title"" style=""margin:0 0 20px;font-size:17px;font-weight:800;color:#111827;font-family:Arial,sans-serif"">{toName}</p>
 
    <p class=""dm-muted"" style=""margin:0 0 24px;font-size:14px;color:#4b5563;line-height:1.6;font-family:Arial,sans-serif"">
      Talep ettiginiz parcanin kargosu <strong style=""color:#e03131"">{gecikenGunSayisi} gundur</strong> gelmedi.
      Lutfen kargo durumunu kontrol edin.
    </p>
 
    <table class=""dm-box"" border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%""
        style=""background:#fef2f2;border:1px solid #fecaca;border-left:4px solid #e03131;border-radius:10px;margin-bottom:20px"">
      <tr><td style=""padding:20px 22px"">
        <div class=""dm-title"" style=""font-size:17px;font-weight:900;color:#111827;margin-bottom:14px;font-family:Arial,sans-serif"">{parcaAdi}</div>
        <table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"">
          <tr>
            <td style=""padding:7px 12px 7px 0;font-size:13px;color:#6b7280;white-space:nowrap;vertical-align:top;font-family:Arial,sans-serif"">Parca No</td>
            <td style=""padding:7px 0;font-size:13px;font-weight:600;color:#1f2937;font-family:Arial,sans-serif"">{parcaNo}</td>
          </tr>
          <tr>
            <td style=""padding:7px 12px 7px 0;font-size:13px;color:#6b7280;white-space:nowrap;vertical-align:top;font-family:Arial,sans-serif"">Hastane</td>
            <td style=""padding:7px 0;font-size:13px;font-weight:600;color:#1f2937;font-family:Arial,sans-serif"">{hastaneAdi}</td>
          </tr>
          <tr>
            <td style=""padding:7px 12px 7px 0;font-size:13px;color:#6b7280;white-space:nowrap;vertical-align:top;font-family:Arial,sans-serif"">Adet</td>
            <td style=""padding:7px 0;font-size:13px;font-weight:600;color:#1f2937;font-family:Arial,sans-serif"">{adet}</td>
          </tr>
          <tr>
            <td style=""padding:7px 12px 7px 0;font-size:13px;color:#6b7280;white-space:nowrap;vertical-align:top;font-family:Arial,sans-serif"">Istek Tarihi</td>
            <td style=""padding:7px 0;font-size:13px;font-weight:600;color:#1f2937;font-family:Arial,sans-serif"">{istekTarihi:dd.MM.yyyy}</td>
          </tr>
          {kargoRow}
          {ticketRow}
        </table>
      </td></tr>
    </table>
 
    <div style=""text-align:center;margin-bottom:8px"">
      <a href=""{istekUrl}"" style=""display:inline-block;background:#e03131;color:#ffffff;text-decoration:none;font-size:15px;font-weight:700;padding:14px 40px;border-radius:10px;font-family:Arial,sans-serif"">Istegi Goruntule &rarr;</a>
    </div>
 
  </td></tr>
 
  <!-- FOOTER -->
  <tr><td class=""dm-footer"" style=""background:#f8fafc;border-radius:0 0 16px 16px;padding:16px 28px;border:1px solid #e2e8f0;border-top:none"">
    <p class=""dm-muted"" style=""margin:0;font-size:11px;color:#9ca3af;line-height:1.5;font-family:Arial,sans-serif"">
      Bu e-posta OZEM Teknik Servis sistemi tarafindan otomatik gonderilmistir.<br>{DateTime.Now:dd.MM.yyyy HH:mm}
    </p>
  </td></tr>
 
</table>
</div>
</body>
</html>";
        }

    }
}