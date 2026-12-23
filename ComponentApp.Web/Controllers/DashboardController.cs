using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class DashboardController : Controller
    {
        private readonly IServisService _servisService;
        private readonly IParcaService _parcaService;
        private readonly IYardimciBirimService _yardimciBirimService;
        private readonly IIsTakvimService _isTakvimService;
        private readonly IKullaniciService _kullaniciService;
        private readonly INotificationService _notificationService;
        private readonly IIstekService _istekService;
        private readonly IEmailService _emailService;          // ── YENİ
        private readonly ILogger<DashboardController> _logger; // ── YENİ
        private readonly ComponentAppDbContext _context;

        public DashboardController(
            IServisService servisService,
            IParcaService parcaService,
            IYardimciBirimService yardimciBirimService,
            IIsTakvimService isTakvimService,
            IKullaniciService kullaniciService,
            INotificationService notificationService,
            IIstekService istekService,
            IEmailService emailService,
            ILogger<DashboardController> logger, ComponentAppDbContext context)
        {
            _servisService = servisService;
            _parcaService = parcaService;
            _yardimciBirimService = yardimciBirimService;
            _isTakvimService = isTakvimService;
            _kullaniciService = kullaniciService;
            _notificationService = notificationService;
            _istekService = istekService;
            _emailService = emailService;
            _logger = logger;
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var kullanicilar = _kullaniciService.GetAllKullanicilar()
                .Select(k => new SelectListItem
                {
                    Value = k.KullaniciId.ToString(),
                    Text = $"{k.Isim} {k.Soyisim}"
                }).ToList();

            var kargosuGelmeyen = _istekService.GetAllIstekler().Count(x => !x.GeldiMi);

            var vm = new DashboardViewModel
            {
                ServisSayisi = _servisService.GetAll().Count(),
                ParcaSayisi = _parcaService.GetAllParcalar().Count(),
                DevamEdenServisSayisi = _servisService.GetActive().Count(),
                KargosuGelmeyen = kargosuGelmeyen,
                YardimciBirimSayisi = _yardimciBirimService.GetAllBirimler().Count(),
                Kullanicilar = kullanicilar,
                Events = new List<CalendarEventVm>()
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GetCalendarEvents(DateTime start, DateTime end)
        {
            var list = await _isTakvimService.GetRangeAsync(start, end);
            var res = list.Select(x => new
            {
                id = x.Id,
                title = x.Baslik,
                start = x.Baslangic,
                end = x.Bitis,
                allDay = false,
                extendedProps = new
                {
                    aciklama = x.Aciklama,
                    sonTarih = x.SonTarih,
                    tamamlandi = x.TamamlandiMi,
                    olusturanKullaniciId = x.OlusturanKullaniciId,
                    olusturanAd = x.OlusturanKullanici != null
                        ? $"{x.OlusturanKullanici.Isim} {x.OlusturanKullanici.Soyisim}" : ""
                }
            });
            return Json(res);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCalendarEvent([FromBody] CalendarTaskDto dto)
        {
            if (dto == null) return BadRequest("Boş istek.");
            if (!ModelState.IsValid) return BadRequest("Zorunlu alanlar eksik.");
            if (!dto.Baslangic.HasValue) return BadRequest("Başlangıç zorunlu.");
            if (!dto.OlusturanKullaniciId.HasValue || dto.OlusturanKullaniciId.Value <= 0)
                return BadRequest("Oluşturan kullanıcı zorunlu.");

            var title = (dto.Baslik ?? "").Trim();
            if (string.IsNullOrWhiteSpace(title)) return BadRequest("Başlık zorunlu.");

            var e = new IsTakvimGorev
            {
                Baslik = title,
                Aciklama = dto.Aciklama,
                Baslangic = dto.Baslangic.Value,
                Bitis = dto.Bitis,
                SonTarih = dto.SonTarih,
                TamamlandiMi = dto.TamamlandiMi,
                OlusturanKullaniciId = dto.OlusturanKullaniciId.Value,
                OlusturmaTarihi = DateTime.Now
            };

            var id = await _isTakvimService.CreateAsync(e);

            var mentionedIds = (dto.MentionedUserIds ?? new List<int>())
                .Where(x => x > 0).Distinct().ToList();

            if (mentionedIds.Count > 0)
            {
                await _isTakvimService.SetMentionsAsync(id, mentionedIds, dto.OlusturanKullaniciId.Value);

                var creator = await _kullaniciService.GetByIdAsync(dto.OlusturanKullaniciId.Value);
                var creatorName = creator != null ? $"{creator.Isim} {creator.Soyisim}" : "Bir kullanıcı";

                foreach (var uid in mentionedIds)
                {
                    if (uid == dto.OlusturanKullaniciId.Value) continue;

                    // ── Bildirim ─────────────────────────────────────────
                    await _notificationService.CreateAsync(new Notification
                    {
                        UserId = uid,
                        Title = "Görevde etiketlendiniz",
                        Body = $"{creatorName} sizi \"{title}\" görevinde etiketledi.",
                        EntityType = "Task",
                        EntityId = id,
                        Severity = NotificationSeverity.Info,
                        CreatedAt = DateTime.Now
                    });

                    // ── Mail ─────────────────────────────────────────────
                    await SendGorevMailAsync(uid, creatorName, title,
                        dto.Baslangic.Value, dto.SonTarih, dto.Aciklama, id);
                }
            }

            return Json(new { success = true, id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCalendarEvent([FromBody] CalendarTaskDto dto)
        {
            if (dto == null) return BadRequest("Boş istek.");
            if (!dto.Id.HasValue || dto.Id.Value <= 0) return BadRequest("Id zorunlu.");
            if (!dto.OlusturanKullaniciId.HasValue || dto.OlusturanKullaniciId.Value <= 0)
                return BadRequest("Oluşturan kullanıcı zorunlu.");
            if (!dto.Baslangic.HasValue) return BadRequest("Başlangıç zorunlu.");

            var e = await _isTakvimService.GetByIdAsync(dto.Id.Value);
            if (e == null) return NotFound();

            var title = (dto.Baslik ?? "").Trim();
            if (string.IsNullOrWhiteSpace(title)) return BadRequest("Başlık zorunlu.");

            var oldMentionIds = await _isTakvimService.GetMentionedUserIdsAsync(e.Id);

            e.Baslik = title;
            e.Aciklama = dto.Aciklama;
            e.Baslangic = dto.Baslangic.Value;
            e.Bitis = dto.Bitis;
            e.SonTarih = dto.SonTarih;
            e.TamamlandiMi = dto.TamamlandiMi;
            e.OlusturanKullaniciId = dto.OlusturanKullaniciId.Value;

            await _isTakvimService.UpdateAsync(e);

            var newMentionIds = (dto.MentionedUserIds ?? new List<int>())
                .Where(x => x > 0).Distinct().ToList();

            await _isTakvimService.SetMentionsAsync(e.Id, newMentionIds, dto.OlusturanKullaniciId.Value);

            // Sadece YENİ eklenen kişilere bildirim + mail
            var added = newMentionIds.Except(oldMentionIds).ToList();
            if (added.Count > 0)
            {
                var creator = await _kullaniciService.GetByIdAsync(dto.OlusturanKullaniciId.Value);
                var creatorName = creator != null ? $"{creator.Isim} {creator.Soyisim}" : "Bir kullanıcı";

                foreach (var uid in added)
                {
                    if (uid == dto.OlusturanKullaniciId.Value) continue;

                    await _notificationService.CreateAsync(new Notification
                    {
                        UserId = uid,
                        Title = "Görevde etiketlendiniz",
                        Body = $"{creatorName} sizi \"{title}\" görevinde etiketledi.",
                        EntityType = "Task",
                        EntityId = e.Id,
                        Severity = NotificationSeverity.Info,
                        CreatedAt = DateTime.Now
                    });

                    await SendGorevMailAsync(uid, creatorName, title,
                        dto.Baslangic.Value, dto.SonTarih, dto.Aciklama, e.Id);
                }
            }

            return Json(new { success = true });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCalendarEvent([FromBody] int id)
        {
            if (id <= 0) return BadRequest("Id geçersiz.");
            await _isTakvimService.DeleteAsync(id);
            return Json(new { success = true });
        }

        // ── Notification endpoints ────────────────────────────────────────

        [HttpGet]
        public async Task<IActionResult> GetNotifications(int take = 10)
        {
            var userId = _kullaniciService.GetCurrentUserId();
            var list = await _notificationService.GetLatestAsync(userId, take);
            var unread = await _notificationService.GetUnreadCountAsync(userId);
            var res = list.Select(n => new {
                id = n.Id,
                title = n.Title,
                body = n.Body,
                entityType = n.EntityType,
                entityId = n.EntityId,
                severity = n.Severity.ToString(),
                isRead = n.IsRead,
                createdAt = n.CreatedAt
            });
            return Json(new { unreadCount = unread, items = res });
        }

        [HttpGet]
        public async Task<IActionResult> GetUnreadNotificationCount()
        {
            var userId = _kullaniciService.GetCurrentUserId();
            var unread = await _notificationService.GetUnreadCountAsync(userId);
            return Json(new { unread });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkNotificationRead([FromBody] int id)
        {
            var userId = _kullaniciService.GetCurrentUserId();
            await _notificationService.MarkAsReadAsync(userId, id);
            return Json(new { success = true });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllNotificationsRead()
        {
            var userId = _kullaniciService.GetCurrentUserId();
            await _notificationService.MarkAllAsReadAsync(userId);
            return Json(new { success = true });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteTaskFromNotification([FromBody] int notificationId)
        {
            var userId = _kullaniciService.GetCurrentUserId();
            var ok = await _notificationService.TryCompleteTaskFromNotificationAsync(userId, notificationId);
            return Json(new { success = ok });
        }

        [HttpGet]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var task = await _isTakvimService.GetByIdAsync(id);
            if (task == null) return NotFound();
            var mentionIds = await _isTakvimService.GetMentionedUserIdsAsync(id);
            return Json(new
            {
                id = task.Id,
                baslik = task.Baslik,
                aciklama = task.Aciklama,
                baslangic = task.Baslangic,
                bitis = task.Bitis,
                sonTarih = task.SonTarih,
                tamamlandiMi = task.TamamlandiMi,
                olusturanKullaniciId = task.OlusturanKullaniciId,
                mentionedUserIds = mentionIds
            });
        }

        // ── Private yardımcı ─────────────────────────────────────────────

        private async Task SendGorevMailAsync(
            int kullaniciId,
            string etiketleyenAd,
            string gorevBaslik,
            DateTime baslangic,
            DateTime? sonTarih,
            string? aciklama,
            int gorevId)
        {
            try
            {
                var kullanici = await _kullaniciService.GetByIdAsync(kullaniciId);
                if (kullanici == null || string.IsNullOrWhiteSpace(kullanici.Email)) return;

                var toName = $"{kullanici.Isim} {kullanici.Soyisim}".Trim();

                await _emailService.SendGorevEtiketAsync(
                    toEmail: kullanici.Email,
                    toName: toName,
                    gorevBaslik: gorevBaslik,
                    etiketleyenAd: etiketleyenAd,
                    baslangic: baslangic,
                    sonTarih: sonTarih,
                    aciklama: aciklama,
                    gorevId: gorevId);

                _logger.LogInformation(
                    "Görev etiketi maili gönderildi. KullaniciId:{id} Görev:{gorev}",
                    kullaniciId, gorevBaslik);
            }
            catch (Exception ex)
            {
                // Mail gönderilemese bile işlem durmasın — sadece logla
                _logger.LogWarning(ex,
                    "Görev etiketi maili gönderilemedi. KullaniciId:{id}", kullaniciId);
            }
        }


        [HttpGet]
        public async Task<IActionResult> KpiDetay(string tip)
        {
            switch (tip)
            {
                case "toplam":
                    {
                        var toplam = await _context.Servisler.CountAsync();
                        var acik = await _context.Servisler.CountAsync(s => s.KapanmaTarih == null);
                        var kapali = toplam - acik;

                        var sonServisler = await _context.Servisler
                            .Include(s => s.Kurum)
                            .Include(s => s.Cihaz)
                            .OrderByDescending(s => s.KayitTarihi)
                            .Take(8)
                            .Select(s => new
                            {
                                id = s.Id,
                                formNo = s.FormNo,
                                kurum = s.Kurum != null ? s.Kurum.HastaneAdi : "-",
                                cihaz = s.Cihaz != null ? s.Cihaz.CihazAdi : (s.CihazAdiArsiv ?? "-"),
                                kapali = s.KapanmaTarih != null,
                                tarih = s.KayitTarihi
                            })
                            .ToListAsync();

                        return Json(new { ozet = new { toplam, acik, kapali }, liste = sonServisler });
                    }

                case "devam":
                    {
                        var devamList = await _context.Servisler
                            .Where(s => s.KapanmaTarih == null)
                            .Include(s => s.Kurum)
                            .Include(s => s.Cihaz)
                            .Include(s => s.Durum)
                            .OrderByDescending(s => s.KayitTarihi)
                            .Take(10)
                            .Select(s => new
                            {
                                id = s.Id,
                                formNo = s.FormNo,
                                kurum = s.Kurum != null ? s.Kurum.HastaneAdi : "-",
                                cihaz = s.Cihaz != null ? s.Cihaz.CihazAdi : (s.CihazAdiArsiv ?? "-"),
                                durum = s.Durum != null ? s.Durum.Ad : "-",
                                tarih = s.KayitTarihi
                            })
                            .ToListAsync();

                        return Json(new { liste = devamList });
                    }

                case "kargo":
                    {
                        var kargoList = await _context.Istekler
                            .Where(i => i.GeldiMi != true)
                            .Include(i => i.Parca)
                            .Include(i => i.Hastane)
                            .OrderByDescending(i => i.TarihSaat)
                            .Take(10)
                            .Select(i => new
                            {
                                id = i.IstekId,
                                parca = i.Parca != null ? i.Parca.ParcaTanimi : "-",
                                hastane = i.Hastane != null ? i.Hastane.HastaneAdi : "-",
                                adet = i.Adet,
                                tarih = i.TarihSaat
                            })
                            .ToListAsync();

                        return Json(new { liste = kargoList });
                    }

                case "yardimci":
                    {
                        // ⚠️ DİKKAT: YardimciBirim entity/DbSet adı ve property isimleri
                        // projenizdeki gerçek modele göre farklıysa burayı düzenleyin.
                        // Aşağıdaki isimler daha önceki konuşmalardaki YardimciBirimIndex
                        // view'ından tahmin edilmiştir (BirimAdi, Marka, Model, Durum, Hastane).
                        var ybList = await _context.YardimciBirimler
                            .Include(y => y.Hastane)
                            .OrderByDescending(y => y.Id)
                            .Take(10)
                            .Select(y => new
                            {
                                id = y.Id,
                                birimAdi = y.BirimAdi,
                                hastane = y.Hastane != null ? y.Hastane.HastaneAdi : "-",
                                durum = y.Durum
                            })
                            .ToListAsync();

                        return Json(new { liste = ybList });
                    }

                default:
                    return BadRequest("Geçersiz tip.");
            }
        }

    }
}