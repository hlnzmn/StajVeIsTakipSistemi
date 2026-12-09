using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using StajVeIsTakipSistemi.Business;
using StajVeIsTakipSistemi.Entities;

namespace StajVeIsTakipSistemi
{
    public partial class FrmStajEkle : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        BasvuruManager manager = new BasvuruManager();

        public FrmStajEkle()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSirketAdi.Text) || string.IsNullOrWhiteSpace(txtPozisyon.Text))
            {
                XtraMessageBox.Show("Lütfen Şirket Adı ve Pozisyon alanlarını doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Sirket yeniSirket = new Sirket
                {
                    SirketAdi = txtSirketAdi.Text.Trim(),
                    Sehir = txtSehir.Text.Trim(),
                    Sektor = txtSektor.Text.Trim()
                };
                manager.SirketEkle(yeniSirket);

                StajBasvurusu yeniStaj = new StajBasvurusu
                {
                    SirketId = yeniSirket.Id,
                    PozisyonAdi = txtPozisyon.Text.Trim(),
                    StajGunSayisi = Convert.ToInt32(spnGunSayisi.Value),
                    ZorunluStajMi = chkZorunluMu.Checked,
                    BasvuruTarihi = DateTime.Now,
                    Durum = "Başvuruldu",
                    Notlar = txtNotlar.Text.Trim()
                };
                manager.StajBasvurusuEkle(yeniStaj);

                XtraMessageBox.Show("Staj başvurusu başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}