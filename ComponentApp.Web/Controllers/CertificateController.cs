using Microsoft.AspNetCore.Mvc;
using ComponentApp.Data.Context;
using ComponentApp.Data.Models;
using Spire.Doc;
using System.IO;
using System.Linq;

namespace ComponentApp.Web.Controllers
{
    public class CertificateController : Controller
    {
        private readonly ComponentAppDbContext _context;

        public CertificateController(ComponentAppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult CreateCertificate()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCertificate(string isim, string cihaz, string tarih, string trainer, string kurum)
        {
            if (string.IsNullOrEmpty(isim) || string.IsNullOrEmpty(cihaz) ||
                string.IsNullOrEmpty(tarih) || string.IsNullOrEmpty(trainer) || string.IsNullOrEmpty(kurum))
            {
                return BadRequest("Gerekli alanlar eksik.");
            }

            var counter = _context.CertificateCounter.FirstOrDefault(c => c.Id == 1);
            if (counter == null) return StatusCode(500, "Sayaç bulunamadı.");

            int yeniSertifikaNo = counter.LastNumber + 1;
            counter.LastNumber = yeniSertifikaNo;
            _context.SaveChanges();

            string sertifikaNo = yeniSertifikaNo.ToString();

            var docPath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "CertificateTemplate.doc");
            if (!System.IO.File.Exists(docPath))
                return NotFound("Şablon bulunamadı: " + docPath);

            Document doc = new Document();
            doc.LoadFromFile(docPath);

            doc.Replace("{İsim}", isim, true, true);
            doc.Replace("{Cihaz}", cihaz, true, true);
            doc.Replace("{Tarih}", tarih, true, true);
            doc.Replace("{Trainer}", trainer, true, true);
            doc.Replace("{SertifikaNo}", sertifikaNo, true, true);
            doc.Replace("{Kurum}", kurum, true, true);

            var tempPdfPath = Path.Combine(Path.GetTempPath(), $"{sertifikaNo}_Certificate_{isim}.pdf");
            doc.SaveToFile(tempPdfPath, FileFormat.PDF);

            var fileBytes = System.IO.File.ReadAllBytes(tempPdfPath);
            System.IO.File.Delete(tempPdfPath);

            return File(fileBytes, "application/pdf", $"{sertifikaNo}_Certificate_{isim}.pdf");
        }
    }
}
