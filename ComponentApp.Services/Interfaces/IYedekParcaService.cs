using ComponentApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Interfaces
{
    public interface IYedekParcaService
    {
        IEnumerable<YedekParca> GetAll();
        YedekParca? GetById(int id);
        void Add(YedekParca parca);
        void Update(YedekParca parca);
        void Delete(int id);
        Task AddRangeAsync(IEnumerable<YedekParca> items, CancellationToken cancellationToken = default);
        // Yeni eklenen:
        IEnumerable<YedekParca> Search(string keyword);
        IEnumerable<YedekParca> GetByServisId(int servisId);

    }
}
