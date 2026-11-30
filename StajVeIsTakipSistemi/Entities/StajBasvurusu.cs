namespace StajVeIsTakipSistemi.Entities
{
    public class StajBasvurusu : Basvuru
    {
        public int StajGunSayisi { get; set; } 
        public bool ZorunluStajMi { get; set; }

        public override string OzetBilgiGetir()
        {
            string tur = ZorunluStajMi ? "Zorunlu Staj" : "Gönüllü Staj";
            return $"[STAJ - {tur}] {PozisyonAdi} ({StajGunSayisi} Gün) - {Durum}";
        }
    }
}