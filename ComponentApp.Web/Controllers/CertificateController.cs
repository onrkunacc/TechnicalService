using Microsoft.AspNetCore.Mvc;
using Spire.Doc;

namespace ComponentApp.Web.Controllers
{
    public class CertificateController : Controller
    {
        [HttpGet]
        public IActionResult CreateCertificate()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCertificate(string isim, string cihaz, string tarih, string trainer, string sertifikaNo, string kurum)
        {
            // Gerekli parametrelerin boş olup olmadığını kontrol ediyoruz
            if (string.IsNullOrEmpty(isim) || string.IsNullOrEmpty(cihaz) || string.IsNullOrEmpty(tarih) ||
                string.IsNullOrEmpty(trainer) || string.IsNullOrEmpty(sertifikaNo) || string.IsNullOrEmpty(kurum))
            {
                throw new ArgumentException("Gerekli parametreler eksik.");
            }


            var docPath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "CertificateTemplate.doc");

            if (!System.IO.File.Exists(docPath))
            {
                throw new FileNotFoundException("Belge bulunamadı: " + docPath);
            }

            Document doc = new Document();
            doc.LoadFromFile(docPath);

            // Yer tutucuları parametrelerle değiştiriyoruz
            doc.Replace("{İsim}", isim, true, true);
            doc.Replace("{Cihaz}", cihaz, true, true);
            doc.Replace("{Tarih}", tarih, true, true);
            doc.Replace("{Trainer}", trainer, true, true);
            doc.Replace("{SertifikaNo}", sertifikaNo, true, true);
            doc.Replace("{Kurum}", kurum, true, true);

            // wwwroot/certificates klasörünü kontrol ediyoruz
            var certificatesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/certificates");

            if (!Directory.Exists(certificatesFolder))
            {
                Directory.CreateDirectory(certificatesFolder);
            }

            // PDF olarak kaydetme
            var pdfFilePath = Path.Combine(certificatesFolder, $"{sertifikaNo}_Certificate_{isim}.pdf");
            doc.SaveToFile(pdfFilePath, Spire.Doc.FileFormat.PDF);

            // PDF dosyasını indiriyoruz
            var fileBytes = System.IO.File.ReadAllBytes(pdfFilePath);
            return File(fileBytes, "application/pdf", $"{sertifikaNo}_Certificate_{isim}.pdf");
        }
    }
}
