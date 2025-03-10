using ComponentApp.Data.Interfaces;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Services.Services
{
    public class KullaniciStokService : IKullaniciStokService
    {
        private readonly IRepository<Kullanici_Stok> _kullaniciStokRepository;
        private readonly IRepository<Stok_Parcalar> _stokParcalarRepository;
        public KullaniciStokService(IRepository<Kullanici_Stok> kullaniciStokRepository,IRepository<Stok_Parcalar> stokParcalarRepository)
        {
            _kullaniciStokRepository = kullaniciStokRepository;
            _stokParcalarRepository = stokParcalarRepository;
        }

        public void AddStokToKullanici(int kullaniciId, string parcaAdi, string parcaSeriNo, int adet)
        {
            // Stokta yeterli parça var mı kontrol et
            var stokParca = _stokParcalarRepository.GetAll().FirstOrDefault(s => s.ParcaSeriNo == parcaSeriNo);
            if (stokParca == null || stokParca.Adet < adet)
            {
                throw new Exception("Stokta yeterli miktarda parça yok.");
            }

            // Kullanıcı stok güncellemesi
            var mevcutStok = _kullaniciStokRepository.GetAll()
                                                     .FirstOrDefault(k => k.KullaniciId == kullaniciId && k.ParcaSeriNo == parcaSeriNo);
            if (mevcutStok != null)
            {
                mevcutStok.Adet += adet;
                _kullaniciStokRepository.Update(mevcutStok);
            }
            else
            {
                var yeniStok = new Kullanici_Stok
                {
                    KullaniciId = kullaniciId,
                    ParcaAdi = parcaAdi,
                    ParcaSeriNo = parcaSeriNo,
                    Adet = adet
                };
                _kullaniciStokRepository.Add(yeniStok);
            }

            // Stoktan parçayı düş
            stokParca.Adet -= adet;
            if (stokParca.Adet == 0)
            {
                _stokParcalarRepository.Delete(stokParca);
            }
            else
            {
                _stokParcalarRepository.Update(stokParca);
            }
            _kullaniciStokRepository.Save();
            _stokParcalarRepository.Save();
        }


        public IEnumerable<Kullanici_Stok> GetAllKullaniciStok()
        {
            return _kullaniciStokRepository.GetAll();
        }

        public IEnumerable<Kullanici_Stok> GetStokByKullaniciId(int kullaniciId)
        {
            return _kullaniciStokRepository.GetAll().Where(k => k.KullaniciId == kullaniciId);
        }

        public bool RemoveStokFromKullanici(int kullaniciId, string parcaSeriNo, int adet)
        {
            var mevcutStok = _kullaniciStokRepository.GetAll()
                .FirstOrDefault(k => k.KullaniciId == kullaniciId && k.ParcaSeriNo == parcaSeriNo);

            if (mevcutStok != null && mevcutStok.Adet >= adet)
            {
                mevcutStok.Adet -= adet;

                if (mevcutStok.Adet == 0)
                {
                    _kullaniciStokRepository.Delete(mevcutStok);
                }
                else
                {
                    _kullaniciStokRepository.Update(mevcutStok);
                }

                // Kullanıcıdan düşülen parçayı tekrar genel stoğa ekle
                var stokParca = _stokParcalarRepository.GetAll().FirstOrDefault(s => s.ParcaSeriNo == parcaSeriNo);
                if (stokParca != null)
                {
                    stokParca.Adet += adet;
                    _stokParcalarRepository.Update(stokParca);
                }
                else
                {
                    _stokParcalarRepository.Add(new Stok_Parcalar
                    {
                        ParcaAdi = mevcutStok.ParcaAdi,
                        ParcaSeriNo = parcaSeriNo,
                        Adet = adet
                    });
                }

                _kullaniciStokRepository.Save();
                _stokParcalarRepository.Save();
                return true;
            }
            return false;
        }
    }
}
