using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace StajVeIsTakipSistemi
{
    public partial class FrmAiOnYazi : XtraForm
    {
        private static readonly HttpClient _http = new HttpClient();

        public FrmAiOnYazi()
        {
            InitializeComponent();
        }

        private async void btnUret_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtSirketAdi.Text) || string.IsNullOrWhiteSpace(txtPozisyon.Text))
            {
                XtraMessageBox.Show("Lütfen Ad Soyad, Şirket Adı ve Pozisyon alanlarını doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ad = txtAdSoyad.Text.Trim();
            string sirket = txtSirketAdi.Text.Trim();
            string pozisyon = txtPozisyon.Text.Trim();
            string tur = string.IsNullOrWhiteSpace(cmbBasvuruTuru.Text) ? "Staj Başvurusu" : cmbBasvuruTuru.Text;
            string yetenek = string.IsNullOrWhiteSpace(txtYetenekler.Text) ? "C#, Nesne Yönelimli Programlama ve veri tabanı yönetimi" : txtYetenekler.Text.Trim();

            btnUret.Enabled = false;
            btnUret.Text = "Yazılıyor...";

            try
            {
                string yol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gemini_api_key.txt");
                string key = File.Exists(yol) ? File.ReadAllText(yol).Trim() : "";

                if (!string.IsNullOrEmpty(key))
                    txtOnYazi.Text = await GeminiSorAsync(key, ad, sirket, pozisyon, tur, yetenek);
                else
                    txtOnYazi.Text = YedekMetin(ad, sirket, pozisyon, tur, yetenek);
            }
            catch (Exception ex)
            {
                txtOnYazi.Text = YedekMetin(ad, sirket, pozisyon, tur, yetenek);
                XtraMessageBox.Show("AI yoğun olduğu için yedek şablon kullanıldı: " + ex.Message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnUret.Text = "Ön Yazı Üret";
                btnUret.Enabled = true;
            }
        }

        private async Task<string> GeminiSorAsync(string key, string ad, string sirket, string pozisyon, string tur, string yetenek)
        {
            string[] modeller = { "gemini-3.5-flash-lite", "gemini-2.5-flash-lite", "gemini-3-flash-preview" };
            string prompt = $"Profesyonel bir İK uzmanı gibi Türkçe, kurumsal bir ön yazı yaz. Sadece metni ver.\nAday: {ad}, Şirket: {sirket}, Pozisyon: {pozisyon}, Tür: {tur}, Yetenekler: {yetenek}";
            string json = JsonSerializer.Serialize(new { contents = new[] { new { parts = new[] { new { text = prompt } } } } });

            foreach (string m in modeller)
            {
                string url = $"https://generativelanguage.googleapis.com/v1beta/models/{m}:generateContent?key={key}";
                using var icerik = new StringContent(json, Encoding.UTF8, "application/json");
                var yanit = await _http.PostAsync(url, icerik);
                string govde = await yanit.Content.ReadAsStringAsync();

                if (yanit.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(govde);
                    string metin = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString() ?? "";
                    return metin.Replace("\n", Environment.NewLine).Trim();
                }
            }
            throw new Exception("Tüm modeller şu an yoğun.");
        }

        private string YedekMetin(string ad, string sirket, string pozisyon, string tur, string yetenek)
        {
            return $"Sayın {sirket} İnsan Kaynakları Yetkilisi,{Environment.NewLine}{Environment.NewLine}" +
                   $"{sirket} bünyesindeki {pozisyon} ({tur}) pozisyonu için başvurumu sunarım. {yetenek} alanlarındaki yetkinliklerimle ekibinize değer katmayı hedefliyorum.{Environment.NewLine}{Environment.NewLine}" +
                   $"Saygılarımla,{Environment.NewLine}{ad}";
        }

        private void btnKopyala_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOnYazi.Text)) return;
            Clipboard.SetText(txtOnYazi.Text);
            XtraMessageBox.Show("Panoya kopyalandı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}