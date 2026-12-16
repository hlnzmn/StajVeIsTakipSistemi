using System;
using System.Collections.Generic;
using StajVeIsTakipSistemi.DataAccess;
using StajVeIsTakipSistemi.Entities;

namespace StajVeIsTakipSistemi.Business
{
    public class BasvuruManager
    {
        private readonly GenelRepository<Sirket> _sirketRepo = new GenelRepository<Sirket>();
        private readonly GenelRepository<StajBasvurusu> _stajRepo = new GenelRepository<StajBasvurusu>();
        private readonly GenelRepository<IsBasvurusu> _isRepo = new GenelRepository<IsBasvurusu>();
        private readonly GenelRepository<Mulakat> _mulakatRepo = new GenelRepository<Mulakat>();

        public void SirketEkle(Sirket sirket) => _sirketRepo.Ekle(sirket);
        public List<Sirket> TumSirketleriGetir() => _sirketRepo.TumunuGetir();

        public void StajBasvurusuEkle(StajBasvurusu staj)
        {
            if (staj.StajGunSayisi <= 0)
                throw new Exception("Staj gün sayısı 0'dan büyük olmalıdır!");
            _stajRepo.Ekle(staj);
        }
        public List<StajBasvurusu> TumStajBasvurulariniGetir() => _stajRepo.TumunuGetir();

        public void StajDurumGuncelle(int id, string yeniDurum)
        {
            StajBasvurusu staj = _stajRepo.IdIleGetir(id);
            if (staj != null)
            {
                staj.Durum = yeniDurum;
                _stajRepo.Guncelle(staj);
            }
        }

        public void StajBasvurusuSil(int id)
        {
            _stajRepo.Sil(id);
        }

        public void IsBasvurusuEkle(IsBasvurusu isBasvurusu)
        {
            if (string.IsNullOrWhiteSpace(isBasvurusu.PozisyonAdi))
                throw new Exception("Pozisyon adı boş bırakılamaz!");
            _isRepo.Ekle(isBasvurusu);
        }
        public List<IsBasvurusu> TumIsBasvurulariniGetir() => _isRepo.TumunuGetir();

        public void IsDurumGuncelle(int id, string yeniDurum)
        {
            IsBasvurusu isBasvuru = _isRepo.IdIleGetir(id);
            if (isBasvuru != null)
            {
                isBasvuru.Durum = yeniDurum;
                _isRepo.Guncelle(isBasvuru);
            }
        }

        public void IsBasvurusuSil(int id)
        {
            _isRepo.Sil(id);
        }

        public void MulakatEkle(Mulakat mulakat) => _mulakatRepo.Ekle(mulakat);
    }
}