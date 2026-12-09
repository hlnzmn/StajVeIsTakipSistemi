using DevExpress.XtraBars;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using StajVeIsTakipSistemi.Business;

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
                gridControl1.DataSource = manager.TumStajBasvurulariniGetir();
                gridView1.BestFitColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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