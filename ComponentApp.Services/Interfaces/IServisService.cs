using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IServisService
    {
        IEnumerable<Servis> GetAll();
        IEnumerable<Servis> GetActive();
        IEnumerable<Servis> GetClosed();
        Servis? GetById(int id);
        void Add(Servis servis);
        void Update(Servis servis);
        void Delete(int id);
        void CloseServis(int id, int kapatanId, DateTime? tarih);
        void UpdateDurum(int servisId, string durumAdi);
        IEnumerable<Servis> GetByPersonel(int kullaniciId);
        IEnumerable<Servis> GetByDateRange(DateTime start, DateTime end);
        Task<IEnumerable<Servis>> GetByHastaneIdAsync(int hastaneId);
    }
}
