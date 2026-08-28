// File: ComponentApp.Services/BackgroundServices/KargoGecikmeKontrolService.cs
using ComponentApp.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ComponentApp.Services.BackgroundServices
{
    /// <summary>
    /// Her gün belirli bir saatte çalışır; 3 günü geçen kargo isteklerini
    /// kontrol edip ilgili kullanıcıya mail gönderir.
    /// </summary>
    public class KargoGecikmeKontrolService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<KargoGecikmeKontrolService> _logger;

        // Kaç günü geçen istekler için uyarı gönderilsin
        private const int GECIKME_GUN_SINIRI = 3;

        // Kontrol her gün hangi saatte yapılsın (24 saat formatı)
        private const int KONTROL_SAATI = 9;

        public KargoGecikmeKontrolService(
            IServiceProvider services,
            ILogger<KargoGecikmeKontrolService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("KargoGecikmeKontrolService başlatıldı.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await KontrolEtVeMailGonder();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "KargoGecikmeKontrolService çalışırken hata oluştu.");
                }

                // Bir sonraki çalışma zamanını hesapla (yarın saat 09:00)
                var simdi = DateTime.Now;
                var siradaki = simdi.Date.AddDays(1).AddHours(KONTROL_SAATI);
                if (simdi.Hour < KONTROL_SAATI)
                    siradaki = simdi.Date.AddHours(KONTROL_SAATI);

                var bekleme = siradaki - simdi;
                if (bekleme < TimeSpan.Zero) bekleme = TimeSpan.FromHours(24);

                _logger.LogInformation("Sıradaki kargo kontrolü: {tarih}", siradaki);

                try
                {
                    await Task.Delay(bekleme, stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        }

        private async Task KontrolEtVeMailGonder()
        {
            using var scope = _services.CreateScope();
            var istekService = scope.ServiceProvider.GetRequiredService<IIstekService>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            var gecikenler = istekService.GetGecikenIstekler(GECIKME_GUN_SINIRI);

            if (!gecikenler.Any())
            {
                _logger.LogInformation("Geciken kargo isteği bulunamadı.");
                return;
            }

            _logger.LogInformation("{sayi} adet geciken kargo isteği bulundu.", gecikenler.Count);

            foreach (var istek in gecikenler)
            {
                try
                {
                    var email = istek.IsteyenKullanici?.Email;
                    if (string.IsNullOrWhiteSpace(email))
                    {
                        _logger.LogWarning("İstekId {id} için kullanıcı e-postası yok, atlandı.", istek.IstekId);
                        continue;
                    }

                    var toName = $"{istek.IsteyenKullanici?.Isim} {istek.IsteyenKullanici?.Soyisim}".Trim();
                    var gecikenGun = (int)(DateTime.Now - (istek.TarihSaat ?? DateTime.Now)).TotalDays;

                    await emailService.SendKargoGecikmeAsync(
                        toEmail: email,
                        toName: toName,
                        parcaAdi: istek.Parca?.ParcaTanimi ?? "Parça",
                        parcaNo: istek.Parca?.ParcaNo ?? "-",
                        hastaneAdi: istek.Hastane?.HastaneAdi ?? "-",
                        adet: istek.Adet,
                        istekTarihi: istek.TarihSaat ?? DateTime.Now,
                        gecikenGunSayisi: gecikenGun,
                        kargoAdi: istek.KargoAdi,
                        cmsTicketNo: istek.CmsTicketNo,
                        istekId: istek.IstekId);

                    istekService.MarkGecikmeBildirimGonderildi(istek.IstekId);

                    _logger.LogInformation(
                        "Kargo gecikme maili gönderildi. İstekId:{id} Email:{email}",
                        istek.IstekId, email);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex,
                        "Kargo gecikme maili gönderilemedi. İstekId:{id}", istek.IstekId);
                }
            }
        }
    }
}