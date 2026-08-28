using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string htmlBody);
        Task SendGorevEtiketAsync(
            string toEmail,
            string toName,
            string gorevBaslik,
            string etiketleyenAd,
            DateTime baslangic,
            DateTime? sonTarih,
            string? aciklama,
            int gorevId);


        Task SendKargoGecikmeAsync(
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
            int istekId);
    }
}
