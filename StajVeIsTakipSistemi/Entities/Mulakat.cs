using System;

namespace StajVeIsTakipSistemi.Entities
{
    public class Mulakat
    {
        public int Id { get; set; }

        public int BasvuruId { get; set; }
        public Basvuru Basvuru { get; set; }

        public DateTime MulakatTarihi { get; set; }
        public string MulakatTuru { get; set; } 
     
        private int _puan;
        public int Puan
        {
            get { return _puan; }
            set
            {
                if (value < 0 || value > 100)
                    throw new Exception("Mülakat puanı 0 ile 100 arasında olmalıdır!");
                _puan = value;
            }
        }
    }
}