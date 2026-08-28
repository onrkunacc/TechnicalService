// File: ComponentApp.Services/BackgroundServices/GenelBelgeOtomatikSilmeService.cs
using ComponentApp.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ComponentApp.Services.BackgroundServices
{
    /// <summary>
    /// Her gün çalışır; silinme tarihi geçmiş Genel Belgeleri
    /// diskten ve veritabanından otomatik olarak kaldırır.
    /// </summary>
    public class GenelBelgeOtomatikSilmeService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<GenelBelgeOtomatikSilmeService> _logger;

        private const int KONTROL_SAATI = 3; // gece 03:00 — kullanıcı trafiği az iken

        public GenelBelgeOtomatikSilmeService(
            IServiceProvider services,
            ILogger<GenelBelgeOtomatikSilmeService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("GenelBelgeOtomatikSilmeService başlatıldı.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _services.CreateScope();
                    var belgeService = scope.ServiceProvider.GetRequiredService<IGenelBelgeService>();
                    var silinen = await belgeService.DeleteExpiredAsync();

                    if (silinen > 0)
                        _logger.LogInformation("{sayi} adet süresi geçen genel belge otomatik silindi.", silinen);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "GenelBelgeOtomatikSilmeService çalışırken hata oluştu.");
                }

                var simdi = DateTime.Now;
                var siradaki = simdi.Date.AddDays(1).AddHours(KONTROL_SAATI);
                if (simdi.Hour < KONTROL_SAATI)
                    siradaki = simdi.Date.AddHours(KONTROL_SAATI);

                var bekleme = siradaki - simdi;
                if (bekleme < TimeSpan.Zero) bekleme = TimeSpan.FromHours(24);

                try { await Task.Delay(bekleme, stoppingToken); }
                catch (TaskCanceledException) { break; }
            }
        }
    }
}