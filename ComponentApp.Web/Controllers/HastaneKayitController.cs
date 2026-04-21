using ComponentApp.Common.DTO;
using ComponentApp.Services.Interfaces;
using ComponentApp.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComponentApp.Web.Controllers
{
    [Route("[controller]/[action]")]
    public class HastaneKayitController : Controller
    {
        private readonly IHastaneKayitService _hastaneKayitService;
        private readonly IHastaneService _hastaneService;
        private readonly IHastaneKayitExportService _exportService;
        private readonly ILogger<HastaneKayitController> _logger;

        public HastaneKayitController(
            IHastaneKayitService hastaneKayitService,
            IHastaneService hastaneService,
            IHastaneKayitExportService exportService,
            ILogger<HastaneKayitController> logger)
        {
            _hastaneKayitService = hastaneKayitService;
            _hastaneService = hastaneService;
            _exportService = exportService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] HastaneKayitFilterVm filterVm, CancellationToken ct)
        {
            try
            {
                var dto = new HastaneKayitFilterDto
                {
                    HastaneId = filterVm.HastaneId,
                    KayitTuru = filterVm.KayitTuru,
                    Durum = filterVm.Durum,
                    AramaMetni = filterVm.AramaMetni,
                    BaslangicTarihi = filterVm.BaslangicTarihi,
                    BitisTarihi = filterVm.BitisTarihi
                };

                var rows = await _hastaneKayitService.GetRowsAsync(dto, ct);

                var vm = new HastaneKayitFilterVm
                {
                    HastaneId = filterVm.HastaneId,
                    KayitTuru = string.IsNullOrWhiteSpace(filterVm.KayitTuru) ? "Tum" : filterVm.KayitTuru,
                    Durum = filterVm.Durum,
                    AramaMetni = filterVm.AramaMetni,
                    BaslangicTarihi = filterVm.BaslangicTarihi,
                    BitisTarihi = filterVm.BitisTarihi,

                    Rows = rows.Select(x => new HastaneKayitRowVm
                    {
                        Id = x.Id,
                        KayitTuru = x.KayitTuru,
                        HastaneId = x.HastaneId,
                        HastaneAdi = x.HastaneAdi,
                        Adi = x.Adi,
                        Marka = x.Marka,
                        Model = x.Model,
                        SeriNo = x.SeriNo,
                        Durum = x.Durum,
                        Konum = x.Konum,
                        Tarih = x.Tarih,
                        SonBakimTarihi = x.SonBakimTarihi,
                        Notlar = x.Notlar
                    }).ToList()
                };

                FillDropdowns(vm);

                vm.ToplamKayit = vm.Rows.Count;
                vm.ToplamHastane = vm.Rows.Count(x => x.KayitTuru == "Hastane");
                vm.ToplamYardimciBirim = vm.Rows.Count(x => x.KayitTuru == "Yardımcı Birim");
                vm.ToplamCihaz = vm.Rows.Count(x => x.KayitTuru == "Cihaz");

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hastane kayıtları ekranı yüklenirken hata oluştu.");
                TempData["Error"] = "Kayıtlar yüklenirken hata oluştu.";

                var vm = new HastaneKayitFilterVm();
                FillDropdowns(vm);
                return View(vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Excel([FromQuery] HastaneKayitFilterVm filterVm, CancellationToken ct)
        {
            try
            {
                var dto = new HastaneKayitFilterDto
                {
                    HastaneId = filterVm.HastaneId,
                    KayitTuru = filterVm.KayitTuru,
                    Durum = filterVm.Durum,
                    AramaMetni = filterVm.AramaMetni,
                    BaslangicTarihi = filterVm.BaslangicTarihi,
                    BitisTarihi = filterVm.BitisTarihi
                };

                var rows = await _hastaneKayitService.GetRowsAsync(dto, ct);

                var bytes = _exportService.CreateExcel(rows);

                return File(
                    bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"HastaneKayitlari_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Excel çıktısı alınırken hata oluştu.");
                TempData["Error"] = "Excel çıktısı oluşturulamadı.";
                return RedirectToAction(nameof(Index), filterVm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Pdf([FromQuery] HastaneKayitFilterVm filterVm, CancellationToken ct)
        {
            try
            {
                var dto = new HastaneKayitFilterDto
                {
                    HastaneId = filterVm.HastaneId,
                    KayitTuru = filterVm.KayitTuru,
                    Durum = filterVm.Durum,
                    AramaMetni = filterVm.AramaMetni,
                    BaslangicTarihi = filterVm.BaslangicTarihi,
                    BitisTarihi = filterVm.BitisTarihi
                };

                var rows = await _hastaneKayitService.GetRowsAsync(dto, ct);

                var bytes = _exportService.CreatePdf(rows, dto);

                return File(
                    bytes,
                    "application/pdf",
                    $"HastaneKayitlari_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PDF çıktısı alınırken hata oluştu.");
                TempData["Error"] = "PDF çıktısı oluşturulamadı.";
                return RedirectToAction(nameof(Index), filterVm);
            }
        }

        private void FillDropdowns(HastaneKayitFilterVm vm)
        {
            vm.Hastaneler = _hastaneService.GetAllHastaneler()
                .OrderBy(x => x.HastaneAdi)
                .Select(x => new SelectListItem
                {
                    Value = x.HastaneId.ToString(),
                    Text = x.HastaneAdi,
                    Selected = vm.HastaneId == x.HastaneId
                })
                .ToList();

            vm.KayitTurleri = new List<SelectListItem>
            {
                new() { Value = "Tum", Text = "Tümü", Selected = vm.KayitTuru == "Tum" || string.IsNullOrWhiteSpace(vm.KayitTuru) },
                new() { Value = "YardimciBirim", Text = "Yardımcı Birim", Selected = vm.KayitTuru == "YardimciBirim" },
                new() { Value = "Cihaz", Text = "Cihaz", Selected = vm.KayitTuru == "Cihaz" }
            };

            vm.Durumlar = new List<SelectListItem>
            {
                new() { Value = "", Text = "Tümü", Selected = string.IsNullOrWhiteSpace(vm.Durum) },
                new() { Value = "Aktif", Text = "Aktif", Selected = vm.Durum == "Aktif" },
                new() { Value = "Pasif", Text = "Pasif", Selected = vm.Durum == "Pasif" },
                new() { Value = "Arızalı", Text = "Arızalı", Selected = vm.Durum == "Arızalı" },
                new() { Value = "Bakımda", Text = "Bakımda", Selected = vm.Durum == "Bakımda" }
            };
        }
    }
}