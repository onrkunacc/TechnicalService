using ComponentApp.Data.Interfaces;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;

namespace ComponentApp.Services.Services
{
    public class ParcaService : IParcaService
    {
        private readonly IRepository<Parca> _parcaRepository;
        private readonly IRepository<Istek> _istekRepository;
        private readonly IRepository<Stok_Parcalar> _stokParcaRepository;

        public ParcaService(
            IRepository<Parca> parcaRepository,
            IRepository<Istek> istekRepository,
            IRepository<Stok_Parcalar> stokParcaRepository)
        {
            _parcaRepository = parcaRepository;
            _istekRepository = istekRepository;
            _stokParcaRepository = stokParcaRepository;
        }

        public void AddIstek(Istek istek)
        {
            istek.TarihSaat = DateTime.Now;
            _istekRepository.Add(istek);
        }

        public void AddParca(Parca parca)
        {
            _parcaRepository.Add(parca);
        }

        public void DeleteParcaById(int id)
        {
            var parca = _parcaRepository.GetById(id);
            if (parca != null)
            {
                _parcaRepository.Delete(parca);
            }
        }

        public IQueryable<Parca> GetAllParcalar()
        {
            return _parcaRepository.GetAll();
        }

        public Parca GetParcaById(int id)
        {
            return _parcaRepository.GetById(id);
        }

        public void UpdateParca(Parca parca)
        {
            _parcaRepository.Update(parca);
        }

        public List<Stok_Parcalar> GetStokParcalar()
        {
            return _stokParcaRepository.GetAll().ToList();
        }

        // ═══════════════════════════════════════════════════════════════
        // YENİ: Merkezi stok yönetimi
        // Stok_Parcalar tablosuyla Parca eşleştirmesi ParcaTanimi + ParcaNo
        // üzerinden yapılıyor (mevcut GetStokDurumu mantığıyla aynı).
        // ═══════════════════════════════════════════════════════════════

        private Stok_Parcalar? FindStok(Parca parca)
        {
            if (parca == null) return null;
            var ad = (parca.ParcaTanimi ?? "").Trim().ToLower();
            var no = (parca.ParcaNo ?? "").Trim().ToLower();

            // ÖNEMLİ: Karşılaştırma bellekte yapılır (ToList). Veritabanı tarafında Trim() sadece
            // boşluğu kırpar; ad sonunda TAB / satır sonu gibi karakterler varsa eşleşme kaçıyordu.
            // C# Trim() her türlü boşluğu kırpar (servis formundaki stok göstergesi ile aynı mantık).
            return _stokParcaRepository.GetAll()
                .ToList()
                .FirstOrDefault(s =>
                    (s.ParcaAdi ?? "").Trim().ToLower() == ad &&
                    (s.ParcaSeriNo ?? "").Trim().ToLower() == no);
        }

        public int GetStokAdedi(int parcaId)
        {
            var parca = GetParcaById(parcaId);
            if (parca == null) return 0;
            var stok = FindStok(parca);
            return stok?.Adet ?? 0;
        }

        public bool StokYeterliMi(int parcaId, int istenenAdet)
        {
            if (istenenAdet <= 0) return true;
            return GetStokAdedi(parcaId) >= istenenAdet;
        }

        public void StoktanDus(int parcaId, int adet)
        {
            if (adet <= 0) return;

            var parca = GetParcaById(parcaId);
            if (parca == null)
                throw new InvalidOperationException("Parça bulunamadı.");

            var stok = FindStok(parca);
            var mevcut = stok?.Adet ?? 0;

            if (mevcut < adet)
                throw new InvalidOperationException(
                    $"'{parca.ParcaTanimi}' için stokta yeterli parça yok. " +
                    $"Mevcut: {mevcut}, İstenen: {adet}. " +
                    $"Bu parçayı kullanabilmek için önce stoğa giriş yapılmalı.");

            stok!.Adet -= adet;
            _stokParcaRepository.Update(stok);
            _stokParcaRepository.Save();
        }

        public void StogaEkle(int parcaId, int adet)
        {
            if (adet <= 0) return;

            var parca = GetParcaById(parcaId);
            if (parca == null) return;

            var stok = FindStok(parca);
            if (stok != null)
            {
                stok.Adet += adet;
                stok.StokDurumu = "Stokta";
                _stokParcaRepository.Update(stok);
            }
            else
            {
                _stokParcaRepository.Add(new Stok_Parcalar
                {
                    ParcaAdi = parca.ParcaTanimi,
                    ParcaSeriNo = parca.ParcaNo,
                    Adet = adet,
                    StokDurumu = "Stokta"
                });
            }
            _stokParcaRepository.Save();
        }
    }
}