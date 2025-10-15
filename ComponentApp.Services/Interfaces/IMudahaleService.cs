using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IMudahaleService
    {
        // Listeleme
        IEnumerable<ServisMudahale> GetByServisId(int servisId);
        IEnumerable<ServisMudahale> GetByPersonel(int personelId);
        ServisMudahale? GetById(int id);

        // CRUD işlemleri
        void Add(ServisMudahale mudahale);
        void Update(ServisMudahale mudahale);
        void Delete(int id);

        // Süre hesaplama (raporlama için)
        TimeSpan GetTotalWorkingTime(int servisId);
        TimeSpan GetTotalTravelTime(int servisId);

        // Ek yardımcı fonksiyonlar
        bool HasActiveMudahale(int servisId);
        IEnumerable<ServisMudahale> GetAll(); // Yönetim raporlamaları için
    }
}
