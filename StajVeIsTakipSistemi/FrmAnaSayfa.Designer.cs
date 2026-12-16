namespace StajVeIsTakipSistemi
{
    partial class FrmAnaSayfa
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnYeniStaj = new DevExpress.XtraBars.BarButtonItem();
            btnYeniIs = new DevExpress.XtraBars.BarButtonItem();
            btnAiOnYazi = new DevExpress.XtraBars.BarButtonItem();
            btnYenile = new DevExpress.XtraBars.BarButtonItem();
            btnDurumGuncelle = new DevExpress.XtraBars.BarButtonItem();
            btnKayitSil = new DevExpress.XtraBars.BarButtonItem();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // ribbon
            // 
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbon.ExpandCollapseItem, btnYeniStaj, btnYeniIs, btnAiOnYazi, btnYenile, btnDurumGuncelle, btnKayitSil });
            ribbon.Location = new Point(0, 0);
            ribbon.MaxItemId = 7;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbon.Size = new Size(1148, 231);
            ribbon.StatusBar = ribbonStatusBar;
            // 
            // btnYeniStaj
            // 
            btnYeniStaj.Caption = "Yeni Staj Başvurusu";
            btnYeniStaj.Id = 1;
            btnYeniStaj.Name = "btnYeniStaj";
            btnYeniStaj.ItemClick += barButtonItem1_ItemClick;
            // 
            // btnYeniIs
            // 
            btnYeniIs.Caption = "Yeni İş Başvurusu";
            btnYeniIs.Id = 2;
            btnYeniIs.Name = "btnYeniIs";
            btnYeniIs.ItemClick += btnYeniIs_ItemClick;
            // 
            // btnAiOnYazi
            // 
            btnAiOnYazi.Caption = "AI Ön Yazı Üret";
            btnAiOnYazi.Id = 3;
            btnAiOnYazi.Name = "btnAiOnYazi";
            btnAiOnYazi.ItemClick += btnAiOnYazi_ItemClick;
            // 
            // btnYenile
            // 
            btnYenile.Caption = "Listeyi Yenile";
            btnYenile.Id = 4;
            btnYenile.Name = "btnYenile";
            btnYenile.ItemClick += btnYenile_ItemClick;
            // 
            // btnDurumGuncelle
            // 
            btnDurumGuncelle.Caption = "Durumu Güncelle";
            btnDurumGuncelle.Id = 5;
            btnDurumGuncelle.Name = "btnDurumGuncelle";
            btnDurumGuncelle.ItemClick += btnDurumGuncelle_ItemClick;
            // 
            // btnKayitSil
            // 
            btnKayitSil.Caption = "Seçili Kaydı Sil";
            btnKayitSil.Id = 6;
            btnKayitSil.Name = "btnKayitSil";
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "Başvuru Yönetimi";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(btnYeniStaj);
            ribbonPageGroup1.ItemLinks.Add(btnYeniIs);
            ribbonPageGroup1.ItemLinks.Add(btnAiOnYazi);
            ribbonPageGroup1.ItemLinks.Add(btnYenile);
            ribbonPageGroup1.ItemLinks.Add(btnDurumGuncelle);
            ribbonPageGroup1.ItemLinks.Add(btnKayitSil);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "İşlemler";
            // 
            // ribbonStatusBar
            // 
            ribbonStatusBar.Location = new Point(0, 662);
            ribbonStatusBar.Name = "ribbonStatusBar";
            ribbonStatusBar.Ribbon = ribbon;
            ribbonStatusBar.Size = new Size(1148, 36);
            // 
            // gridControl1
            // 
            gridControl1.Dock = DockStyle.Fill;
            gridControl1.Location = new Point(0, 231);
            gridControl1.MainView = gridView1;
            gridControl1.MenuManager = ribbon;
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new Size(1148, 431);
            gridControl1.TabIndex = 2;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            // 
            // FrmAnaSayfa
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1148, 698);
            Controls.Add(gridControl1);
            Controls.Add(ribbon);
            Controls.Add(ribbonStatusBar);
            Name = "FrmAnaSayfa";
            Ribbon = ribbon;
            StatusBar = ribbonStatusBar;
            Text = "FrmAnaSayfa";
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.BarButtonItem btnYeniStaj;
        private DevExpress.XtraBars.BarButtonItem btnYeniIs;
        private DevExpress.XtraBars.BarButtonItem btnAiOnYazi;
        private DevExpress.XtraBars.BarButtonItem btnYenile;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraBars.BarButtonItem btnDurumGuncelle;
        private DevExpress.XtraBars.BarButtonItem btnKayitSil;
    }
}