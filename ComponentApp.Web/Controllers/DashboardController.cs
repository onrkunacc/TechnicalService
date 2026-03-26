using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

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

        public DashboardController(
            IServisService servisService,
            IParcaService parcaService,
            IYardimciBirimService yardimciBirimService,
            IIsTakvimService isTakvimService,
            IKullaniciService kullaniciService,
            INotificationService notificationService,
            IIstekService istekService)
        {
            _servisService = servisService;
            _parcaService = parcaService;
            _yardimciBirimService = yardimciBirimService;
            _isTakvimService = isTakvimService;
            _kullaniciService = kullaniciService;
            _notificationService = notificationService;
            _istekService = istekService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var kullanicilar = _kullaniciService.GetAllKullanicilar()
                .Select(k => new SelectListItem
                {
                    Value = k.KullaniciId.ToString(),
                    Text = $"{k.Isim} {k.Soyisim}"
                })
                .ToList();

            var kargosuGelmeyen = _istekService.GetAllIstekler()
               .Count(x => !x.GeldiMi);

            var vm = new DashboardViewModel
            {
                ServisSayisi = _servisService.GetAll().Count(),
                ParcaSayisi = _parcaService.GetAllParcalar().Count(),
                DevamEdenServisSayisi = _servisService.GetActive().Count(),
                KargosuGelmeyen = kargosuGelmeyen,
                YardimciBirimSayisi = _yardimciBirimService.GetAllBirimler().Count(),
                Kullanicilar = kullanicilar,
                Events = new List<CalendarEventVm>() // ajax ile gelecek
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

                    // JS tarafı bununla set edecek
                    olusturanKullaniciId = x.OlusturanKullaniciId,

                    olusturanAd = x.OlusturanKullanici != null
                        ? $"{x.OlusturanKullanici.Isim} {x.OlusturanKullanici.Soyisim}"
                        : ""
                }
            });

            return Json(res);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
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

            // ✅ Mentions + Notifications
            var mentionedIds = (dto.MentionedUserIds ?? new List<int>())
                .Where(x => x > 0)
                .Distinct()
                .ToList();

            if (mentionedIds.Count > 0)
            {
                // Not: TaskMention ekleme işlemini IsTakvimService içine de taşıyabilirsiniz.
                await _isTakvimService.SetMentionsAsync(taskId: id, mentionedUserIds: mentionedIds, mentionedByUserId: dto.OlusturanKullaniciId.Value);

                var creator = await _kullaniciService.GetByIdAsync(dto.OlusturanKullaniciId.Value);
                var creatorName = creator != null ? $"{creator.Isim} {creator.Soyisim}" : "Bir kullanıcı";

                foreach (var uid in mentionedIds)
                {
                    // kişi kendini etiketlediyse spam olmasın (tercih)
                    if (uid == dto.OlusturanKullaniciId.Value) continue;

                    await _notificationService.CreateAsync(new ComponentApp.Data.Models.Notification
                    {
                        UserId = uid,
                        Title = "Görevde etiketlendiniz",
                        Body = $"{creatorName} sizi \"{title}\" görevinde etiketledi.",
                        EntityType = "Task",
                        EntityId = id,
                        Severity = ComponentApp.Data.Models.NotificationSeverity.Info,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            return Json(new { success = true, id });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateCalendarEvent([FromBody] CalendarTaskDto dto)
        {
            if (dto == null) return BadRequest("Boş istek.");
            if (!dto.Id.HasValue || dto.Id.Value <= 0) return BadRequest("Id zorunlu.");
            if (!ModelState.IsValid) return BadRequest("Zorunlu alanlar eksik.");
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
                .Where(x => x > 0)
                .Distinct()
                .ToList();

            await _isTakvimService.SetMentionsAsync(e.Id, newMentionIds, dto.OlusturanKullaniciId.Value);

    
            var added = newMentionIds.Except(oldMentionIds).ToList();
            if (added.Count > 0)
            {
                var creator = await _kullaniciService.GetByIdAsync(dto.OlusturanKullaniciId.Value);
                var creatorName = creator != null ? $"{creator.Isim} {creator.Soyisim}" : "Bir kullanıcı";

                foreach (var uid in added)
                {
                    if (uid == dto.OlusturanKullaniciId.Value) continue;

                    await _notificationService.CreateAsync(new ComponentApp.Data.Models.Notification
                    {
                        UserId = uid,
                        Title = "Görevde etiketlendiniz",
                        Body = $"{creatorName} sizi \"{title}\" görevinde etiketledi.",
                        EntityType = "Task",
                        EntityId = e.Id,
                        Severity = ComponentApp.Data.Models.NotificationSeverity.Info,
                        CreatedAt = DateTime.Now
                    });
                }
            }

            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCalendarEvent([FromBody] int id)
        {
            if (id <= 0) return BadRequest("Id geçersiz.");
            await _isTakvimService.DeleteAsync(id);
            return Json(new { success = true });
        }


        [HttpGet]
        public async Task<IActionResult> GetNotifications(int take = 10)
        {
            var userId = _kullaniciService.GetCurrentUserId();
            var list = await _notificationService.GetLatestAsync(userId, take);
            var unread = await _notificationService.GetUnreadCountAsync(userId);

            var res = list.Select(n => new
            {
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkNotificationRead([FromBody] int id)
        {
            var userId = _kullaniciService.GetCurrentUserId();
            await _notificationService.MarkAsReadAsync(userId, id);
            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllNotificationsRead()
        {
            var userId = _kullaniciService.GetCurrentUserId();
            await _notificationService.MarkAllAsReadAsync(userId);
            return Json(new { success = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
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
    }
}
