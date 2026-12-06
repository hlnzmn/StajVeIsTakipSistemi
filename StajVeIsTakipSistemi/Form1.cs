using System;
using System.Drawing;
using System.Windows.Forms;
using StajVeIsTakipSistemi.Business;
using StajVeIsTakipSistemi.Entities;

namespace StajVeIsTakipSistemi
{
    public partial class Form1 : Form
    {
        BasvuruManager manager = new BasvuruManager();
        YapayZekaServisi aiServisi = new YapayZekaServisi();

        TextBox txtSirket = new TextBox();
        TextBox txtPozisyon = new TextBox();
        Button btnKaydet = new Button();
        Button btnAiYaz = new Button();
        ListBox lstKayitlar = new ListBox();
        RichTextBox rtbAiCevap = new RichTextBox();

        public Form1()
        {
            InitializeComponent();
            EkraniHazirla();
            ListeyiGuncelle();
        }

        void EkraniHazirla()
        {
            this.Text = "Staj ve İş Takip Test Ekranı";
            this.Size = new Size(800, 480);

            txtSirket.Location = new Point(20, 20);
            txtSirket.Width = 250;
            txtSirket.Text = "Aselsan";

            txtPozisyon.Location = new Point(20, 55);
            txtPozisyon.Width = 250;
            txtPozisyon.Text = "Yazılım Stajyeri";

            btnKaydet.Location = new Point(20, 95);
            btnKaydet.Width = 120;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += BtnKaydet_Click;

            btnAiYaz.Location = new Point(150, 95);
            btnAiYaz.Width = 120;
            btnAiYaz.Text = "AI Ön Yazı Üret";
            btnAiYaz.Click += BtnAiYaz_Click;

            lstKayitlar.Location = new Point(20, 140);
            lstKayitlar.Size = new Size(250, 270);

            rtbAiCevap.Location = new Point(300, 20);
            rtbAiCevap.Size = new Size(450, 390);

            this.Controls.Add(txtSirket);
            this.Controls.Add(txtPozisyon);
            this.Controls.Add(btnKaydet);
            this.Controls.Add(btnAiYaz);
            this.Controls.Add(lstKayitlar);
            this.Controls.Add(rtbAiCevap);
        }

        void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                Sirket sirket = new Sirket();
                sirket.SirketAdi = txtSirket.Text;
                sirket.Sehir = "Ankara";
                sirket.Sektor = "Yazılım";
                manager.SirketEkle(sirket);
                StajBasvurusu staj = new StajBasvurusu();
                staj.SirketId = sirket.Id;
                staj.PozisyonAdi = txtPozisyon.Text;
                staj.StajGunSayisi = 20;
                staj.ZorunluStajMi = true;
                manager.StajBasvurusuEkle(staj);

                MessageBox.Show("Kayıt eklendi!");
                ListeyiGuncelle();
            }
            catch (Exception hata)
            {
                string gercekHata = hata.InnerException != null ? hata.InnerException.Message : hata.Message;
                MessageBox.Show("Gerçek Hata: " + gercekHata);
            }
        }
        void ListeyiGuncelle()
        {
            lstKayitlar.Items.Clear();
            var stajlar = manager.TumStajBasvurulariniGetir();

            foreach (var staj in stajlar)
            {
                lstKayitlar.Items.Add(staj.OzetBilgiGetir());
            }
        }
        async void BtnAiYaz_Click(object sender, EventArgs e)
        {
            try
            {
                rtbAiCevap.Text = "Yapay zeka yazıyor, bekleyin...";

                string cevap = await aiServisi.OnYaziOlusturAsync(
                    txtSirket.Text,
                    txtPozisyon.Text,
                    "Staj",
                    "C#, OOP, SQL"
                );

                rtbAiCevap.Text = cevap;
            }
            catch (Exception hata)
            {
                rtbAiCevap.Text = "Hata: " + hata.Message;
            }
        }
    }
}