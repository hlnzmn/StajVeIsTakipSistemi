namespace StajVeIsTakipSistemi
{
    partial class FrmIsEkle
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
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            labelControl6 = new DevExpress.XtraEditors.LabelControl();
            txtNotlar = new DevExpress.XtraEditors.MemoEdit();
            cmbCalismaSekli = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControl7 = new DevExpress.XtraEditors.LabelControl();
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            spnMaas = new DevExpress.XtraEditors.SpinEdit();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            txtSirketAdi = new DevExpress.XtraEditors.TextEdit();
            txtSehir = new DevExpress.XtraEditors.TextEdit();
            txtSektor = new DevExpress.XtraEditors.TextEdit();
            txtPozisyon = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)txtNotlar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbCalismaSekli.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnMaas.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSirketAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSehir.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSektor.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPozisyon.Properties).BeginInit();
            SuspendLayout();

            btnKaydet.Location = new System.Drawing.Point(500, 320);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(168, 51);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "Başvuruyu Kaydet";
            btnKaydet.Click += btnKaydet_Click;

            labelControl6.Location = new System.Drawing.Point(17, 295);
            labelControl6.Name = "labelControl6";
            labelControl6.Size = new System.Drawing.Size(49, 19);
            labelControl6.TabIndex = 12;
            labelControl6.Text = "Notlar:";

            txtNotlar.Location = new System.Drawing.Point(125, 290);
            txtNotlar.Name = "txtNotlar";
            txtNotlar.Size = new System.Drawing.Size(360, 140);
            txtNotlar.TabIndex = 11;

            labelControl7.Location = new System.Drawing.Point(17, 248);
            labelControl7.Name = "labelControl7";
            labelControl7.Size = new System.Drawing.Size(92, 19);
            labelControl7.TabIndex = 10;
            labelControl7.Text = "Çalışma Şekli:";

            cmbCalismaSekli.Location = new System.Drawing.Point(125, 245);
            cmbCalismaSekli.Name = "cmbCalismaSekli";
            cmbCalismaSekli.Properties.Items.AddRange(new object[] { "Tam Zamanlı", "Yarı Zamanlı", "Hibrit", "Uzaktan (Remote)" });
            cmbCalismaSekli.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbCalismaSekli.SelectedIndex = 0;
            cmbCalismaSekli.Size = new System.Drawing.Size(244, 26);
            cmbCalismaSekli.TabIndex = 9;

            labelControl5.Location = new System.Drawing.Point(17, 206);
            labelControl5.Name = "labelControl5";
            labelControl5.Size = new System.Drawing.Size(102, 19);
            labelControl5.TabIndex = 8;
            labelControl5.Text = "Maaş Beklentisi:";

            spnMaas.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnMaas.Location = new System.Drawing.Point(125, 203);
            spnMaas.Name = "spnMaas";
            spnMaas.Properties.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            spnMaas.Properties.MaxValue = new decimal(new int[] { 1000000, 0, 0, 0 });
            spnMaas.Size = new System.Drawing.Size(244, 28);
            spnMaas.TabIndex = 7;

            labelControl4.Location = new System.Drawing.Point(17, 162);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(68, 19);
            labelControl4.TabIndex = 6;
            labelControl4.Text = "Pozisyon:";

            labelControl3.Location = new System.Drawing.Point(17, 70);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(42, 19);
            labelControl3.TabIndex = 5;
            labelControl3.Text = "Şehir:";

            labelControl2.Location = new System.Drawing.Point(17, 116);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(51, 19);
            labelControl2.TabIndex = 4;
            labelControl2.Text = "Sektör:";

            labelControl1.Location = new System.Drawing.Point(17, 23);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(75, 19);
            labelControl1.TabIndex = 3;
            labelControl1.Text = "Şirket Adı:";

            txtSirketAdi.Location = new System.Drawing.Point(125, 20);
            txtSirketAdi.Name = "txtSirketAdi";
            txtSirketAdi.Size = new System.Drawing.Size(244, 26);
            txtSirketAdi.TabIndex = 0;

            txtSehir.Location = new System.Drawing.Point(125, 67);
            txtSehir.Name = "txtSehir";
            txtSehir.Size = new System.Drawing.Size(244, 26);
            txtSehir.TabIndex = 1;

            txtSektor.Location = new System.Drawing.Point(125, 113);
            txtSektor.Name = "txtSektor";
            txtSektor.Size = new System.Drawing.Size(244, 26);
            txtSektor.TabIndex = 2;

            txtPozisyon.Location = new System.Drawing.Point(125, 159);
            txtPozisyon.Name = "txtPozisyon";
            txtPozisyon.Size = new System.Drawing.Size(244, 26);
            txtPozisyon.TabIndex = 3;

            AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(691, 450);
            Controls.Add(btnKaydet);
            Controls.Add(labelControl6);
            Controls.Add(txtNotlar);
            Controls.Add(cmbCalismaSekli);
            Controls.Add(labelControl7);
            Controls.Add(labelControl5);
            Controls.Add(spnMaas);
            Controls.Add(labelControl4);
            Controls.Add(labelControl3);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            Controls.Add(txtSirketAdi);
            Controls.Add(txtSehir);
            Controls.Add(txtSektor);
            Controls.Add(txtPozisyon);
            Name = "FrmIsEkle";
            Text = "Yeni İş Başvurusu";
            ((System.ComponentModel.ISupportInitialize)txtNotlar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbCalismaSekli.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnMaas.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSirketAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSehir.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSektor.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPozisyon.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit txtSirketAdi;
        private DevExpress.XtraEditors.TextEdit txtSehir;
        private DevExpress.XtraEditors.TextEdit txtSektor;
        private DevExpress.XtraEditors.TextEdit txtPozisyon;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.MemoEdit txtNotlar;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.SpinEdit spnMaas;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.ComboBoxEdit cmbCalismaSekli;
    }
}