using Microsoft.AspNetCore.Mvc;
using Spire.Doc;
using System;

namespace ComponentApp.Web.Controllers
{
    public class CertificateController : Controller
    {
        private static readonly object _certLock = new object();

        [HttpGet]
        public IActionResult CreateCertificate()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateCertificate(string isim, string cihaz, string tarih, string trainer, string kurum)
        {
            if (string.IsNullOrEmpty(isim) || string.IsNullOrEmpty(cihaz) || string.IsNullOrEmpty(tarih) ||
                string.IsNullOrEmpty(trainer) || string.IsNullOrEmpty(kurum))
            {
                throw new ArgumentException("Gerekli parametreler eksik.");
            }

            string sertifikaNo;
            var counterPath = Path.Combine(Directory.GetCurrentDirectory(),"cert_counter.txt");

            lock (_certLock)
            {
                int sonNumara = 1204;
                if (System.IO.File.Exists(counterPath))
                {
                    var text = System.IO.File.ReadAllText(counterPath);
                    int.TryParse(text, out sonNumara);
                }

                int yeniSertifikaNo = sonNumara + 1;
                System.IO.File.WriteAllText(counterPath, yeniSertifikaNo.ToString());
                sertifikaNo = yeniSertifikaNo.ToString();
            }


            // Word şablonu
            var docPath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", "CertificateTemplate.doc");
            if (!System.IO.File.Exists(docPath))
                throw new FileNotFoundException("Şablon bulunamadı: " + docPath);

            Document doc = new Document();
            doc.LoadFromFile(docPath);

            doc.Replace("{İsim}", isim, true, true);
            doc.Replace("{Cihaz}", cihaz, true, true);
            doc.Replace("{Tarih}", tarih, true, true);
            doc.Replace("{Trainer}", trainer, true, true);
            doc.Replace("{SertifikaNo}", sertifikaNo, true, true);
            doc.Replace("{Kurum}", kurum, true, true);

            // Geçici PDF oluştur
            var tempPdfPath = Path.Combine(Path.GetTempPath(), $"{sertifikaNo}_Certificate_{isim}.pdf");
            doc.SaveToFile(tempPdfPath, FileFormat.PDF);

            var fileBytes = System.IO.File.ReadAllBytes(tempPdfPath);
            System.IO.File.Delete(tempPdfPath);

            return File(fileBytes, "application/pdf", $"{sertifikaNo}_Certificate_{isim}.pdf");
        }
    }
}
