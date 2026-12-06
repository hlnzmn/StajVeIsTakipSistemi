using System;

namespace StajVeIsTakipSistemi.Entities
{
    public abstract class Basvuru
    {
        public int Id { get; set; }

        public int SirketId { get; set; }
        public Sirket Sirket { get; set; }

        public string PozisyonAdi { get; set; } = "";
        public DateTime BasvuruTarihi { get; set; } = DateTime.Now;

        public string Durum { get; set; } = "Başvuruldu";
        public string Notlar { get; set; } = "";

        public virtual string OzetBilgiGetir()
        {
            return $"{PozisyonAdi} - Durum: {Durum}";
        }
    }
}