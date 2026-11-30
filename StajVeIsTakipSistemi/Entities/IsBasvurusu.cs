using System;

namespace StajVeIsTakipSistemi.Entities
{
    public class IsBasvurusu : Basvuru
    { private decimal _maasBeklentisi;
        public decimal MaasBeklentisi
        {
            get { return _maasBeklentisi; }
            set
            {
                if (value < 0)
                    throw new Exception("Maaş beklentisi sıfırdan küçük olamaz!");
                _maasBeklentisi = value;
            }
        } public string CalismaSekli { get; set; }
 public override string OzetBilgiGetir()
        {
            return $"[İŞ - {CalismaSekli}] {PozisyonAdi} - {Durum}";
        }
    }
}