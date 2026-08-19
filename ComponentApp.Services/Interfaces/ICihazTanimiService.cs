using ComponentApp.Data.Models;

namespace ComponentApp.Services.Interfaces
{
    public interface ICihazTanimiService
    {
        IEnumerable<CihazTanimi> GetAll();
        void Add(string ad);
        void Delete(int id);

        IEnumerable<ModulTipi> GetAllModulTipleri();
        void AddModulTipi(string ad);
        void DeleteModulTipi(int id);
    }
}
