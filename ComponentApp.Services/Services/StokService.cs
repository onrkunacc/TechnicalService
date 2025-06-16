using ComponentApp.Data.Interfaces;
using ComponentApp.Data.Models;
using ComponentApp.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace ComponentApp.Services.Services
{
    public class StokService : IStokService
    {
        private readonly IRepository<Stok_Parcalar> _stokParcalarRepository;
        private readonly IRepository<Kullanici_Stok> _kullaniciStokRepository;

        public StokService(IRepository<Stok_Parcalar> stokParcalarRepository, IRepository<Kullanici_Stok> kullaniciStokRepository)
        {
            _stokParcalarRepository = stokParcalarRepository;
            _kullaniciStokRepository = kullaniciStokRepository;
        }

        public List<Stok_Parcalar> GetAll()
        {
            return _stokParcalarRepository.GetAll().ToList();
        }

        public void ParcaEkle(string parcaAdi, string parcaSeriNo, int adet, string stokDurumu)
        {
            var parca = _stokParcalarRepository.GetAll()
                .FirstOrDefault(p => p.ParcaSeriNo == parcaSeriNo && p.StokDurumu == stokDurumu);

            if (parca != null)
            {
                parca.Adet += adet;
                _stokParcalarRepository.Update(parca);
            }
            else
            {
                _stokParcalarRepository.Add(new Stok_Parcalar
                {
                    ParcaAdi = parcaAdi,
                    ParcaSeriNo = parcaSeriNo,
                    Adet = adet,
                    StokDurumu = stokDurumu
                });
            }

            _stokParcalarRepository.Save();
        }
        public void ParcaCikar(string parcaSeriNo, int adet)
        {
            var parca = _stokParcalarRepository.GetAll().FirstOrDefault(p => p.ParcaSeriNo == parcaSeriNo);

            if (parca != null && parca.Adet >= adet)
            {
                parca.Adet -= adet;

                if (parca.Adet == 0)
                {
                    _stokParcalarRepository.Delete(parca);
                }
                else
                {
                    _stokParcalarRepository.Update(parca);
                }

                _stokParcalarRepository.Save();
            }
        }

        public List<Kullanici_Stok> GetKullaniciStok(int kullaniciId)
        {
            return _kullaniciStokRepository.GetAll().Where(k => k.KullaniciId == kullaniciId).ToList();
        }

        public void KullaniciyaParcaEkle(int kullaniciId, string parcaSeriNo, int adet)
        {
            var kullaniciStok = _kullaniciStokRepository.GetAll().FirstOrDefault(k => k.KullaniciId == kullaniciId && k.ParcaSeriNo == parcaSeriNo);

            if (kullaniciStok != null)
            {
                kullaniciStok.Adet += adet;
                _kullaniciStokRepository.Update(kullaniciStok);
            }
            else
            {
                _kullaniciStokRepository.Add(new Kullanici_Stok
                {
                    KullaniciId = kullaniciId,
                    ParcaSeriNo = parcaSeriNo,
                    Adet = adet
                });
            }

            _kullaniciStokRepository.Save();
        }

        public void KullaniciyaParcaCikar(int kullaniciId, string parcaSeriNo, int adet)
        {
            var kullaniciStok = _kullaniciStokRepository.GetAll().FirstOrDefault(k => k.KullaniciId == kullaniciId && k.ParcaSeriNo == parcaSeriNo);

            if (kullaniciStok != null && kullaniciStok.Adet >= adet)
            {
                kullaniciStok.Adet -= adet;

                if (kullaniciStok.Adet == 0)
                {
                    _kullaniciStokRepository.Delete(kullaniciStok);
                }
                else
                {
                    _kullaniciStokRepository.Update(kullaniciStok);
                }

                _kullaniciStokRepository.Save();
            }
        }
    }
}
