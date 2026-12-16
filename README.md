# Staj ve İş Takip Sistemi (Internship & Job Tracking System)

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-14.0-239120?style=flat-square&logo=csharp)
![DevExpress](https://img.shields.io/badge/DevExpress-WinForms_v26.1.7-FF7200?style=flat-square)
![SQLite](https://img.shields.io/badge/Database-SQLite-003B57?style=flat-square&logo=sqlite)
![Gemini AI](https://img.shields.io/badge/AI-Google_Gemini_API-4285F4?style=flat-square&logo=google)

**Staj ve İş Takip Sistemi**, yazılım mühendisliği ve bilişim alanı öğrencileri ile mezunlarının staj ve iş başvurularını tek bir merkezden profesyonelce yönetebilmeleri, başvuru süreçlerini görsel olarak takip edebilmeleri ve yapay zeka desteğiyle pozisyona özel kurumsal ön yazılar (cover letter) oluşturabilmeleri için geliştirilmiş modern bir masaüstü uygulamasıdır.

---

## Temel Özellikler

* **Merkezi Başvuru Yönetimi (CRUD):** Zorunlu ve gönüllü staj başvuruları ile tam/yarı zamanlı iş başvurularını tek ekranda ekleme, listeleme, durum güncelleme ve silme imkanı.
* **Dinamik Görsel Durum Takibi:** DevExpress `GridView` (`RowCellStyle`) altyapısı kullanılarak başvuru durumlarına (*Başvuruldu*, *Mülakat*, *Kabul Edildi*, *Reddedildi*) göre satır ve hücre bazlı otomatik renklendirme.
* **Yapay Zeka Destekli Ön Yazı (Cover Letter) Üretici:** Google Gemini REST API entegrasyonu sayesinde adayın adı, hedeflenen şirket, pozisyon, başvuru türü ve teknik yetkinliklerine göre kurumsal ve ikna edici Türkçe ön yazı üretimi.
* **Kademeli Yedekleme (Graceful Degradation) Mimarisi:** Bulut API yoğunluklarına veya çevrimdışı çalışma senaryolarına karşı çoklu model geçişi (`gemini-3.5-flash-lite` -> `gemini-2.5-flash-lite` -> `gemini-3-flash-preview`) ve kesintisiz yerel akıllı şablon motoru.
* **Nesne Yönelimli Mimari (OOP):** Kalıtım (`BaseBasvuru`, `StajBasvurusu`, `IsBasvurusu`), kapsülleme ve veri erişim katmanı ayrımı (`BasvuruManager`) prensiplerine uygun modüler yapı.
* **Güvenli Yapılandırma Yönetimi:** API anahtarlarının kaynak koddan ayrıştırılarak yerel yapılandırma dosyası (`gemini_api_key.txt`) veya ortam değişkenleri (`GEMINI_API_KEY`) üzerinden okunması.

---

## Mimari ve Klasör Yapısı
```bash

StajVeIsTakipSistemi/
├── Models/
│   ├── BaseBasvuru.cs        # Ortak başvuru özelliklerini barındıran temel sınıf
│   ├── StajBasvurusu.cs      # Staj türü ve zorunluluk/gün bilgilerini içeren türetilmiş sınıf
│   └── IsBasvurusu.cs        # İş pozisyonu ve çalışma modeli detaylarını içeren türetilmiş sınıf
├── DataAccess/
│   └── GenelRepository.cs     # SQLite veritabanı bağlantısı, tablo oluşturma ve CRUD işlemleri
├── Forms/
│   ├── FrmAnaSayfa.cs        # DevExpress GridControl tabanlı ana kontrol paneli
│   ├── FrmStajEkle.cs        # Staj başvurusu kayıt ekranı
│   ├── FrmIsEkle.cs          # İş başvurusu kayıt ekranı
│   └── FrmAiOnYazi.cs        # Google Gemini API destekli ön yazı üretici modülü
├── Program.cs                # Uygulama başlangıç noktası
└── .gitignore                # Hassas yapılandırma ve derleme dosyaları hariç tutma listesi
```
Kullanılan Teknolojiler KatmanTeknoloji / KütüphaneAçıklamaÇalışma Zamanı & Dil.NET 10 / C#Modern masaüstü uygulama geliştirme altyapısı
Kullanıcı Arayüzü (UI)DevExpress WinForms v26.1.7XtraForm, GridControl, XtraMessageBox bileşenleri
VeritabanıSQLite (Microsoft.Data.Sqlite)Kurulum gerektirmeyen, taşınabilir yerel ilişkisel veritabanı
Yapay Zeka & AğGoogle Gemini API (HttpClient)Asenkron HTTP istekleri ve System.Text.Json ile JSON ayrıştırma

Kurulum ve Çalıştırma
1. Projeyi Klonlayın
git clone [https://github.com/hlnzmn/StajVeIsTakipSistemi.git](https://github.com/hlnzmn/StajVeIsTakipSistemi.git)
cd StajVeIsTakipSistemi
2. Yapay Zeka API Anahtarını Yapılandırın (İsteğe Bağlı)
Uygulamanın bulut tabanlı yapay zeka ön yazı üreticisini kullanmak için:
Google AI Studio üzerinden ücretsiz bir Gemini API anahtarı oluşturun.

Proje kök dizininde (veya derleme çıktı klasörü bin/Debug/net10.0-windows/ içinde) gemini_api_key.txt adında bir dosya oluşturup API anahtarınızı içine yapıştırın.

Visual Studio'da dosya özelliklerinden Çıkış Dizinine Kopyala (Copy to Output Directory) seçeneğini Daha yeniyse kopyala (Copy if newer) olarak ayarlayın.

Not: gemini_api_key.txt dosyası güvenlik amacıyla .gitignore kapsamına alınmıştır. API anahtarı tanımlanmasa dahi uygulama yerel akıllı şablon motoru ile tam işlevsel olarak çalışmaya devam eder.

3. Uygulamayı Başlatın
StajVeIsTakipSistemi.slnx çözüm dosyasını Visual Studio 2022/2026 ile açın ve F5 tuşuna basarak uygulamayı derleyip çalıştırın.

Geliştirici
Helin Özmen — Yazılım Mühendisliği Öğrencisi
