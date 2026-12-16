namespace StajVeIsTakipSistemi
{
    partial class FrmAiOnYazi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblAdSoyad = new DevExpress.XtraEditors.LabelControl();
            txtAdSoyad = new DevExpress.XtraEditors.TextEdit();
            lblSirket = new DevExpress.XtraEditors.LabelControl();
            txtSirketAdi = new DevExpress.XtraEditors.TextEdit();
            lblPozisyon = new DevExpress.XtraEditors.LabelControl();
            txtPozisyon = new DevExpress.XtraEditors.TextEdit();
            lblBasvuruTuru = new DevExpress.XtraEditors.LabelControl();
            cmbBasvuruTuru = new DevExpress.XtraEditors.ComboBoxEdit();
            lblYetenekler = new DevExpress.XtraEditors.LabelControl();
            txtYetenekler = new DevExpress.XtraEditors.TextEdit();
            btnUret = new DevExpress.XtraEditors.SimpleButton();
            btnKopyala = new DevExpress.XtraEditors.SimpleButton();
            lblSonuc = new DevExpress.XtraEditors.LabelControl();
            txtOnYazi = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)txtAdSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSirketAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPozisyon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbBasvuruTuru.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtYetenekler.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtOnYazi.Properties).BeginInit();
            SuspendLayout();

            lblAdSoyad.Location = new System.Drawing.Point(20, 23);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new System.Drawing.Size(74, 19);
            lblAdSoyad.TabIndex = 0;
            lblAdSoyad.Text = "Ad Soyad:";

            txtAdSoyad.Location = new System.Drawing.Point(140, 20);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new System.Drawing.Size(260, 26);
            txtAdSoyad.TabIndex = 1;

            lblSirket.Location = new System.Drawing.Point(20, 63);
            lblSirket.Name = "lblSirket";
            lblSirket.Size = new System.Drawing.Size(75, 19);
            lblSirket.TabIndex = 2;
            lblSirket.Text = "Şirket Adı:";

            txtSirketAdi.Location = new System.Drawing.Point(140, 60);
            txtSirketAdi.Name = "txtSirketAdi";
            txtSirketAdi.Size = new System.Drawing.Size(260, 26);
            txtSirketAdi.TabIndex = 3;

            lblPozisyon.Location = new System.Drawing.Point(20, 103);
            lblPozisyon.Name = "lblPozisyon";
            lblPozisyon.Size = new System.Drawing.Size(68, 19);
            lblPozisyon.TabIndex = 4;
            lblPozisyon.Text = "Pozisyon:";

            txtPozisyon.Location = new System.Drawing.Point(140, 100);
            txtPozisyon.Name = "txtPozisyon";
            txtPozisyon.Size = new System.Drawing.Size(260, 26);
            txtPozisyon.TabIndex = 5;

            lblBasvuruTuru.Location = new System.Drawing.Point(20, 143);
            lblBasvuruTuru.Name = "lblBasvuruTuru";
            lblBasvuruTuru.Size = new System.Drawing.Size(102, 19);
            lblBasvuruTuru.TabIndex = 6;
            lblBasvuruTuru.Text = "Başvuru Türü:";

            cmbBasvuruTuru.Location = new System.Drawing.Point(140, 140);
            cmbBasvuruTuru.Name = "cmbBasvuruTuru";
            cmbBasvuruTuru.Properties.Items.AddRange(new object[] { "Staj Başvurusu", "Tam Zamanlı İş Başvurusu" });
            cmbBasvuruTuru.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbBasvuruTuru.SelectedIndex = 0;
            cmbBasvuruTuru.Size = new System.Drawing.Size(260, 26);
            cmbBasvuruTuru.TabIndex = 7;

            lblYetenekler.Location = new System.Drawing.Point(20, 183);
            lblYetenekler.Name = "lblYetenekler";
            lblYetenekler.Size = new System.Drawing.Size(79, 19);
            lblYetenekler.TabIndex = 8;
            lblYetenekler.Text = "Yetenekler:";

            txtYetenekler.Location = new System.Drawing.Point(140, 180);
            txtYetenekler.Name = "txtYetenekler";
            txtYetenekler.Properties.NullValuePrompt = "Örn: C#, SQL, Nesne Yönelimli Programlama";
            txtYetenekler.Size = new System.Drawing.Size(420, 26);
            txtYetenekler.TabIndex = 9;

            btnUret.Location = new System.Drawing.Point(430, 20);
            btnUret.Name = "btnUret";
            btnUret.Size = new System.Drawing.Size(180, 45);
            btnUret.TabIndex = 10;
            btnUret.Text = "AI Ön Yazı Oluştur";
            btnUret.Click += btnUret_Click;

            btnKopyala.Location = new System.Drawing.Point(430, 80);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new System.Drawing.Size(180, 45);
            btnKopyala.TabIndex = 11;
            btnKopyala.Text = "Metni Kopyala";
            btnKopyala.Click += btnKopyala_Click;

            lblSonuc.Location = new System.Drawing.Point(20, 225);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new System.Drawing.Size(145, 19);
            lblSonuc.TabIndex = 12;
            lblSonuc.Text = "Oluşturulan Ön Yazı:";

            txtOnYazi.Location = new System.Drawing.Point(20, 250);
            txtOnYazi.Name = "txtOnYazi";
            txtOnYazi.Size = new System.Drawing.Size(590, 240);
            txtOnYazi.TabIndex = 13;

            AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(635, 515);
            Controls.Add(lblAdSoyad);
            Controls.Add(txtAdSoyad);
            Controls.Add(lblSirket);
            Controls.Add(txtSirketAdi);
            Controls.Add(lblPozisyon);
            Controls.Add(txtPozisyon);
            Controls.Add(lblBasvuruTuru);
            Controls.Add(cmbBasvuruTuru);
            Controls.Add(lblYetenekler);
            Controls.Add(txtYetenekler);
            Controls.Add(btnUret);
            Controls.Add(btnKopyala);
            Controls.Add(lblSonuc);
            Controls.Add(txtOnYazi);
            Name = "FrmAiOnYazi";
            Text = "AI Ön Yazı Üretici";
            ((System.ComponentModel.ISupportInitialize)txtAdSoyad.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSirketAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPozisyon.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbBasvuruTuru.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtYetenekler.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtOnYazi.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAdSoyad;
        private DevExpress.XtraEditors.TextEdit txtAdSoyad;
        private DevExpress.XtraEditors.LabelControl lblSirket;
        private DevExpress.XtraEditors.TextEdit txtSirketAdi;
        private DevExpress.XtraEditors.LabelControl lblPozisyon;
        private DevExpress.XtraEditors.TextEdit txtPozisyon;
        private DevExpress.XtraEditors.LabelControl lblBasvuruTuru;
        private DevExpress.XtraEditors.ComboBoxEdit cmbBasvuruTuru;
        private DevExpress.XtraEditors.LabelControl lblYetenekler;
        private DevExpress.XtraEditors.TextEdit txtYetenekler;
        private DevExpress.XtraEditors.SimpleButton btnUret;
        private DevExpress.XtraEditors.SimpleButton btnKopyala;
        private DevExpress.XtraEditors.LabelControl lblSonuc;
        private DevExpress.XtraEditors.MemoEdit txtOnYazi;
    }
}