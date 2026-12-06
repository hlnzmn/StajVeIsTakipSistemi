using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StajVeIsTakipSistemi.Business
{
    public class YapayZekaServisi
    {
        private readonly HttpClient _httpClient = new HttpClient();

        private string ApiAnahtariGetir()
        {
            string dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "apikey.txt");
            if (!File.Exists(dosyaYolu))
                throw new Exception("apikey.txt bulunamadı! Lütfen bin/Debug/net10.0-windows klasörüne ekleyin.");

            return File.ReadAllText(dosyaYolu).Trim();
        }

        private async Task<string> GeminiyeSorAsync(string istemMetni)
        {
            string apiKey = ApiAnahtariGetir();
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-4-hydrogen:generateContent?key={apiKey}";

            var istekGovdesi = new
            {
                contents = new[] { new { parts = new[] { new { text = istemMetni } } } }
            };

            string jsonIcerik = JsonSerializer.Serialize(istekGovdesi);
            var httpIcerik = new StringContent(jsonIcerik, Encoding.UTF8, "application/json");

            HttpResponseMessage yanit = await _httpClient.PostAsync(url, httpIcerik);
            string yanitJson = await yanit.Content.ReadAsStringAsync();

            if (!yanit.IsSuccessStatusCode)
                throw new Exception($"Yapay zeka API hatası: {yanit.StatusCode} - {yanitJson}");

            using JsonDocument doc = JsonDocument.Parse(yanitJson);
            return doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();
        }

        public async Task<string> OnYaziOlusturAsync(string sirketAdi, string pozisyon, string basvuruTuru, string yetenekler)
        {
            string prompt = $"Ben 2. sınıf yazılım mühendisliği öğrencisiyim. {sirketAdi} şirketindeki '{pozisyon}' ({basvuruTuru}) pozisyonu için kısa, profesyonel Türkçe bir başvuru ön yazısı yazar mısın? Yeteneklerim: {yetenekler}";
            return await GeminiyeSorAsync(prompt);
        }

        public async Task<string> MulakatSorulariUretAsync(string sirketAdi, string pozisyon)
        {
            string prompt = $"{sirketAdi} şirketindeki '{pozisyon}' pozisyonu için mülakatta sorulabilecek 3 teknik ve 2 İK mülakat sorusunu, kısa ipuçlarıyla Türkçe listeler misin?";
            return await GeminiyeSorAsync(prompt);
        }
    }
}