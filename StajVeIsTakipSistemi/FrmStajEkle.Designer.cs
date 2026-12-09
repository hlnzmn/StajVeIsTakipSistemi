namespace StajVeIsTakipSistemi
{
    partial class FrmStajEkle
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
            components = new System.ComponentModel.Container();
            fluentDesignFormContainer1 = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            labelControl6 = new DevExpress.XtraEditors.LabelControl();
            txtNotlar = new DevExpress.XtraEditors.MemoEdit();
            fluentFormDefaultManager1 = new DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager(components);
            chkZorunluMu = new DevExpress.XtraEditors.CheckEdit();
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            spnGunSayisi = new DevExpress.XtraEditors.SpinEdit();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            txtSirketAdi = new DevExpress.XtraEditors.TextEdit();
            txtSehir = new DevExpress.XtraEditors.TextEdit();
            txtSektor = new DevExpress.XtraEditors.TextEdit();
            txtPozisyon = new DevExpress.XtraEditors.TextEdit();
            fluentDesignFormControl1 = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            fluentDesignFormContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtNotlar.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fluentFormDefaultManager1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkZorunluMu.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnGunSayisi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSirketAdi.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSehir.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSektor.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPozisyon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fluentDesignFormControl1).BeginInit();
            SuspendLayout();

            fluentDesignFormContainer1.Controls.Add(btnKaydet);
            fluentDesignFormContainer1.Controls.Add(labelControl6);
            fluentDesignFormContainer1.Controls.Add(txtNotlar);
            fluentDesignFormContainer1.Controls.Add(chkZorunluMu);
            fluentDesignFormContainer1.Controls.Add(labelControl5);
            fluentDesignFormContainer1.Controls.Add(spnGunSayisi);
            fluentDesignFormContainer1.Controls.Add(labelControl4);
            fluentDesignFormContainer1.Controls.Add(labelControl3);
            fluentDesignFormContainer1.Controls.Add(labelControl2);
            fluentDesignFormContainer1.Controls.Add(labelControl1);
            fluentDesignFormContainer1.Controls.Add(txtSirketAdi);
            fluentDesignFormContainer1.Controls.Add(txtSehir);
            fluentDesignFormContainer1.Controls.Add(txtSektor);
            fluentDesignFormContainer1.Controls.Add(txtPozisyon);
            fluentDesignFormContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            fluentDesignFormContainer1.Location = new System.Drawing.Point(0, 46);
            fluentDesignFormContainer1.Name = "fluentDesignFormContainer1";
            fluentDesignFormContainer1.Size = new System.Drawing.Size(691, 427);
            fluentDesignFormContainer1.TabIndex = 0;

            btnKaydet.Location = new System.Drawing.Point(500, 298);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(168, 51);
            btnKaydet.TabIndex = 13;
            btnKaydet.Text = "Başvuruyu Kaydet";
            btnKaydet.Click += btnKaydet_Click;

            labelControl6.Location = new System.Drawing.Point(17, 281);
            labelControl6.Name = "labelControl6";
            labelControl6.Size = new System.Drawing.Size(49, 19);
            labelControl6.TabIndex = 12;
            labelControl6.Text = "Notlar:";

            txtNotlar.Location = new System.Drawing.Point(91, 271);
            txtNotlar.MenuManager = fluentFormDefaultManager1;
            txtNotlar.Name = "txtNotlar";
            txtNotlar.Size = new System.Drawing.Size(403, 153);
            txtNotlar.TabIndex = 11;

            chkZorunluMu.Location = new System.Drawing.Point(91, 238);
            chkZorunluMu.MenuManager = fluentFormDefaultManager1;
            chkZorunluMu.Name = "chkZorunluMu";
            chkZorunluMu.Properties.Caption = "Zorunlu Staj";
            chkZorunluMu.Size = new System.Drawing.Size(168, 27);
            chkZorunluMu.TabIndex = 10;

            labelControl5.Location = new System.Drawing.Point(5, 208);
            labelControl5.Name = "labelControl5";
            labelControl5.Size = new System.Drawing.Size(80, 19);
            labelControl5.TabIndex = 9;
            labelControl5.Text = "Gün Sayısı:";

            spnGunSayisi.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnGunSayisi.Location = new System.Drawing.Point(91, 204);
            spnGunSayisi.MenuManager = fluentFormDefaultManager1;
            spnGunSayisi.Name = "spnGunSayisi";
            spnGunSayisi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnGunSayisi.Size = new System.Drawing.Size(225, 28);
            spnGunSayisi.TabIndex = 8;

            labelControl4.Location = new System.Drawing.Point(17, 166);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(68, 19);
            labelControl4.TabIndex = 7;
            labelControl4.Text = "Pozisyon:";

            labelControl3.Location = new System.Drawing.Point(43, 74);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(42, 19);
            labelControl3.TabIndex = 6;
            labelControl3.Text = "Şehir:";

            labelControl2.Location = new System.Drawing.Point(34, 120);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(51, 19);
            labelControl2.TabIndex = 5;
            labelControl2.Text = "Sektör:";

            labelControl1.Location = new System.Drawing.Point(10, 23);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(75, 19);
            labelControl1.TabIndex = 4;
            labelControl1.Text = "Şirket Adı:";

            txtSirketAdi.Location = new System.Drawing.Point(91, 20);
            txtSirketAdi.MenuManager = fluentFormDefaultManager1;
            txtSirketAdi.Name = "txtSirketAdi";
            txtSirketAdi.Size = new System.Drawing.Size(244, 26);
            txtSirketAdi.TabIndex = 3;

            txtSehir.Location = new System.Drawing.Point(91, 67);
            txtSehir.MenuManager = fluentFormDefaultManager1;
            txtSehir.Name = "txtSehir";
            txtSehir.Size = new System.Drawing.Size(225, 26);
            txtSehir.TabIndex = 2;

            txtSektor.Location = new System.Drawing.Point(91, 113);
            txtSektor.MenuManager = fluentFormDefaultManager1;
            txtSektor.Name = "txtSektor";
            txtSektor.Size = new System.Drawing.Size(225, 26);
            txtSektor.TabIndex = 1;

            txtPozisyon.Location = new System.Drawing.Point(91, 159);
            txtPozisyon.MenuManager = fluentFormDefaultManager1;
            txtPozisyon.Name = "txtPozisyon";
            txtPozisyon.Size = new System.Drawing.Size(225, 26);
            txtPozisyon.TabIndex = 0;

            fluentDesignFormControl1.FluentDesignForm = this;
            fluentDesignFormControl1.Location = new System.Drawing.Point(0, 0);
            fluentDesignFormControl1.Manager = fluentFormDefaultManager1;
            fluentDesignFormControl1.Name = "fluentDesignFormControl1";
            fluentDesignFormControl1.Size = new System.Drawing.Size(691, 46);
            fluentDesignFormControl1.TabIndex = 2;
            fluentDesignFormControl1.TabStop = false;

            AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(691, 473);
            ControlContainer = fluentDesignFormContainer1;
            Controls.Add(fluentDesignFormContainer1);
            Controls.Add(fluentDesignFormControl1);
            FluentDesignFormControl = fluentDesignFormControl1;
            Name = "FrmStajEkle";
            Text = "Yeni Staj Başvurusu";
            fluentDesignFormContainer1.ResumeLayout(false);
            fluentDesignFormContainer1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtNotlar.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)fluentFormDefaultManager1).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkZorunluMu.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnGunSayisi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSirketAdi.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSehir.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSektor.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPozisyon.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)fluentDesignFormControl1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer fluentDesignFormContainer1;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl fluentDesignFormControl1;
        private DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager fluentFormDefaultManager1;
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
        private DevExpress.XtraEditors.CheckEdit chkZorunluMu;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.SpinEdit spnGunSayisi;
    }
}