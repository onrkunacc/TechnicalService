using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IYardimciBirimServisService
    {
        IQueryable<YardimciBirimServis> GetActive();
        IQueryable<YardimciBirimServis> GetClosed();
        YardimciBirimServis? GetById(int id);
        void Add(YardimciBirimServis servis);
        void Close(int id, int kapatanId, DateTime kapanmaTarih);
        void Update(YardimciBirimServis servis);
        Task<string> GenerateNextFormNoAsync(int year, CancellationToken ct = default);

    }
}
