using DevExpress.XtraBars;
using System;
using System.Collections.Generic;
using System.Data;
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
        }

        private void btnYenile_ItemClick(object sender, ItemClickEventArgs e)
        {
            VerileriListele();
        }
    }
}