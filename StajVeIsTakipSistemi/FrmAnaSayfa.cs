using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using StajVeIsTakipSistemi.Business;
using StajVeIsTakipSistemi.Entities;

namespace StajVeIsTakipSistemi
{
    public partial class FrmAnaSayfa : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        BasvuruManager manager = new BasvuruManager();

        public FrmAnaSayfa()
        {
            InitializeComponent();
            gridView1.RowCellStyle += gridView1_RowCellStyle;
            btnDurumGuncelle.ItemClick += btnDurumGuncelle_ItemClick;
            btnKayitSil.ItemClick += btnKayitSil_ItemClick;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            VerileriListele();
        }

        private void VerileriListele()
        {
            try
            {
                List<Sirket> sirketler = manager.TumSirketleriGetir();
                List<StajBasvurusu> stajListesi = manager.TumStajBasvurulariniGetir();
                List<IsBasvurusu> isListesi = manager.TumIsBasvurulariniGetir();

                DataTable tablo = new DataTable();
                tablo.Columns.Add("Id", typeof(int));
                tablo.Columns.Add("Başvuru Türü", typeof(string));
                tablo.Columns.Add("Şirket Adı", typeof(string));
                tablo.Columns.Add("Pozisyon", typeof(string));
                tablo.Columns.Add("Detay", typeof(string));
                tablo.Columns.Add("Başvuru Tarihi", typeof(string));
                tablo.Columns.Add("Durum", typeof(string));
                tablo.Columns.Add("Notlar", typeof(string));

                foreach (StajBasvurusu staj in stajListesi)
                {
                    string sirketAdi = SirketAdiBul(sirketler, staj.SirketId);
                    string detay = staj.StajGunSayisi + " Gün" + (staj.ZorunluStajMi ? " (Zorunlu)" : " (Gönüllü)");

                    tablo.Rows.Add(staj.Id, "Staj Başvurusu", sirketAdi, staj.PozisyonAdi, detay, staj.BasvuruTarihi.ToShortDateString(), staj.Durum, staj.Notlar);
                }

                foreach (IsBasvurusu isBasvuru in isListesi)
                {
                    string sirketAdi = SirketAdiBul(sirketler, isBasvuru.SirketId);
                    string detay = isBasvuru.CalismaSekli + " - " + isBasvuru.MaasBeklentisi + " TL";

                    tablo.Rows.Add(isBasvuru.Id, "İş Başvurusu", sirketAdi, isBasvuru.PozisyonAdi, detay, isBasvuru.BasvuruTarihi.ToShortDateString(), isBasvuru.Durum, isBasvuru.Notlar);
                }

                gridControl1.DataSource = tablo;
                gridView1.Columns.Clear();
                gridView1.PopulateColumns();
                gridView1.BestFitColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridView1_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.RowHandle < 0) return;

            if (e.Column.FieldName == "Başvuru Türü")
            {
                string tur = e.CellValue?.ToString();
                if (tur == "Staj Başvurusu")
                {
                    e.Appearance.BackColor = Color.FromArgb(227, 242, 253);
                    e.Appearance.ForeColor = Color.FromArgb(13, 71, 161);
                    e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                }
                else if (tur == "İş Başvurusu")
                {
                    e.Appearance.BackColor = Color.FromArgb(243, 229, 245);
                    e.Appearance.ForeColor = Color.FromArgb(74, 20, 140);
                    e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                }
            }
            else if (e.Column.FieldName == "Durum")
            {
                string durum = e.CellValue?.ToString();
                if (durum == "Başvuruldu")
                {
                    e.Appearance.BackColor = Color.FromArgb(255, 248, 225);
                    e.Appearance.ForeColor = Color.FromArgb(230, 81, 0);
                    e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                }
                else if (durum == "Mülakat")
                {
                    e.Appearance.BackColor = Color.FromArgb(224, 247, 250);
                    e.Appearance.ForeColor = Color.FromArgb(0, 96, 100);
                    e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                }
                else if (durum == "Kabul" || durum == "Teklif")
                {
                    e.Appearance.BackColor = Color.FromArgb(232, 245, 233);
                    e.Appearance.ForeColor = Color.FromArgb(27, 94, 32);
                    e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                }
                else if (durum == "Red")
                {
                    e.Appearance.BackColor = Color.FromArgb(255, 235, 238);
                    e.Appearance.ForeColor = Color.FromArgb(183, 28, 28);
                }
            }
        }

        private string SirketAdiBul(List<Sirket> sirketler, int sirketId)
        {
            foreach (Sirket s in sirketler)
            {
                if (s.Id == sirketId)
                {
                    return s.SirketAdi;
                }
            }
            return "Bilinmeyen Şirket";
        }

        private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
        {
            FrmStajEkle frm = new FrmStajEkle();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                VerileriListele();
            }
        }

        private void btnYeniIs_ItemClick(object sender, ItemClickEventArgs e)
        {
            FrmIsEkle frm = new FrmIsEkle();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                VerileriListele();
            }
        }

        private void btnAiOnYazi_ItemClick(object sender, ItemClickEventArgs e)
        {
            FrmAiOnYazi frm = new FrmAiOnYazi();
            frm.ShowDialog();
        }

        private void btnYenile_ItemClick(object sender, ItemClickEventArgs e)
        {
            VerileriListele();
        }

        private void btnDurumGuncelle_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                XtraMessageBox.Show("Lütfen tablodan durumunu güncellemek istediğiniz bir satır seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("Id"));
            string tur = gridView1.GetFocusedRowCellValue("Başvuru Türü").ToString();
            string mevcutDurum = gridView1.GetFocusedRowCellValue("Durum").ToString();

            XtraForm secimFormu = new XtraForm();
            secimFormu.Text = "Başvuru Durumu Güncelle";
            secimFormu.Size = new Size(320, 170);
            secimFormu.StartPosition = FormStartPosition.CenterParent;
            secimFormu.FormBorderStyle = FormBorderStyle.FixedDialog;
            secimFormu.MaximizeBox = false;
            secimFormu.MinimizeBox = false;

            ComboBoxEdit cmbDurum = new ComboBoxEdit();
            cmbDurum.Location = new Point(25, 25);
            cmbDurum.Size = new Size(250, 26);
            cmbDurum.Properties.Items.AddRange(new object[] { "Başvuruldu", "Mülakat", "Kabul", "Red" });
            cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDurum.Text = mevcutDurum;

            SimpleButton btnKaydet = new SimpleButton();
            btnKaydet.Text = "Güncelle";
            btnKaydet.Location = new Point(25, 70);
            btnKaydet.Size = new Size(250, 35);
            btnKaydet.DialogResult = DialogResult.OK;

            secimFormu.Controls.Add(cmbDurum);
            secimFormu.Controls.Add(btnKaydet);

            if (secimFormu.ShowDialog() == DialogResult.OK)
            {
                string yeniDurum = cmbDurum.Text;
                if (tur == "Staj Başvurusu")
                    manager.StajDurumGuncelle(id, yeniDurum);
                else
                    manager.IsDurumGuncelle(id, yeniDurum);

                VerileriListele();
                XtraMessageBox.Show("Başvuru durumu güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnKayitSil_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (gridView1.FocusedRowHandle < 0)
            {
                XtraMessageBox.Show("Lütfen silmek istediğiniz başvuruyu tablodan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(gridView1.GetFocusedRowCellValue("Id"));
            string tur = gridView1.GetFocusedRowCellValue("Başvuru Türü").ToString();
            string sirket = gridView1.GetFocusedRowCellValue("Şirket Adı").ToString();

            DialogResult onay = XtraMessageBox.Show(sirket + " şirketine ait " + tur.ToLower() + " kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                if (tur == "Staj Başvurusu")
                    manager.StajBasvurusuSil(id);
                else
                    manager.IsBasvurusuSil(id);

                VerileriListele();
                XtraMessageBox.Show("Kayıt başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}