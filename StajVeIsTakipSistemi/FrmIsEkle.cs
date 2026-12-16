using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using StajVeIsTakipSistemi.Business;
using StajVeIsTakipSistemi.Entities;

namespace StajVeIsTakipSistemi
{
    public partial class FrmIsEkle : DevExpress.XtraEditors.XtraForm
    {
        BasvuruManager _manager = new BasvuruManager();

        public FrmIsEkle()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtSirketAdi.Text == "" || txtPozisyon.Text == "")
            {
                XtraMessageBox.Show("Lütfen Şirket Adı ve Pozisyon alanlarını doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Sirket yeniSirket = new Sirket();
                yeniSirket.SirketAdi = txtSirketAdi.Text;
                yeniSirket.Sehir = txtSehir.Text;
                yeniSirket.Sektor = txtSektor.Text;

                _manager.SirketEkle(yeniSirket);

                IsBasvurusu yeniIs = new IsBasvurusu();
                yeniIs.SirketId = yeniSirket.Id;
                yeniIs.PozisyonAdi = txtPozisyon.Text;
                yeniIs.MaasBeklentisi = Convert.ToDecimal(spnMaas.Value);
                yeniIs.CalismaSekli = cmbCalismaSekli.Text;
                yeniIs.BasvuruTarihi = DateTime.Now;
                yeniIs.Durum = "Başvuruldu";
                yeniIs.Notlar = txtNotlar.Text;

                _manager.IsBasvurusuEkle(yeniIs);

                XtraMessageBox.Show("İş başvurusu başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception hata)
            {
                XtraMessageBox.Show("Kayıt sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDurumGuncelle_Click(object sender, EventArgs e)
        {

        }

        private void btnKayitSil_Click(object sender, EventArgs e)
        {

        }
    }
}
