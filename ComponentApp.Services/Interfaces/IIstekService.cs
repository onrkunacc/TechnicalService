using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IIstekService
    {
        IQueryable<Istek> GetAllIstekler(); // Tüm istekleri getir
        Istek GetIstekById(int id);         // Tek bir isteği ID'ye göre getir
        void AddIstek(Istek istek);         // Yeni istek ekle
        void UpdateIstek(Istek istek);      // Var olan bir isteği güncelle
        void DeleteIstek(int id);           // Bir isteği ID'ye göre sil

        List<Istek> GetGecikenIstekler(int gunSayisi = 3);
        void MarkGecikmeBildirimGonderildi(int istekId);
    }
}
