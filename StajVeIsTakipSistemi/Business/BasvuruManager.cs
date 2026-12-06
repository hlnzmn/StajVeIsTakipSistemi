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

        public void IsBasvurusuEkle(IsBasvurusu isBasvurusu)
        {
            if (string.IsNullOrWhiteSpace(isBasvurusu.PozisyonAdi))
                throw new Exception("Pozisyon adı boş bırakılamaz!");
            _isRepo.Ekle(isBasvurusu);
        }
        public List<IsBasvurusu> TumIsBasvurulariniGetir() => _isRepo.TumunuGetir();

        public void MulakatEkle(Mulakat mulakat) => _mulakatRepo.Ekle(mulakat);
    }
}