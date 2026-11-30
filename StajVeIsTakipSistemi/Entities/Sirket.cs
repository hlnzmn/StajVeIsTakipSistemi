using System;
using System.Collections.Generic;

namespace StajVeIsTakipSistemi.Entities
{
    public class Sirket
    { public int Id { get; set; }
        private string _sirketAdi;
 public string SirketAdi
        {get { return _sirketAdi; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Şirket adı boş bırakılamaz!");
                _sirketAdi = value.Trim();
            }
        }
 public string Sektor { get; set; }
        public string Sehir { get; set; }
        public List<Basvuru> Basvurular { get; set; } = new List<Basvuru>();
    }
}