# 🌊 Alt Geçit Yönetim (`AltGecisYonetim`)

<p align="left">
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/.NET-11.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 11" />
  <img src="https://img.shields.io/badge/Windows%20Forms-WinForms-0078D6?style=for-the-badge&logo=windows&logoColor=white" alt="Windows Forms" />
  <img src="https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6?style=for-the-badge&logo=windows11&logoColor=white" alt="Windows" />
  <img src="https://img.shields.io/badge/Ders-G%C3%B6rsel%20Programlama-14B8A6?style=for-the-badge" alt="Görsel Programlama" />
</p>

**Alt Geçit Yönetim & İzleme Paneli**, İstanbul’daki beş alt geçitte ani yağışlar sırasında oluşabilecek su baskını riskini izlemek ve operatör müdahalesini hızlandırmak için **C# Windows Forms** ile geliştirilmiş bir masaüstü takip ve karar destek uygulamasıdır.

> Bu proje, **T.C. Doğuş Üniversitesi Meslek Yüksekokulu – Bilgisayar Programcılığı Programı**, **Görsel Programlama** dersi kapsamında (**Öğr. Gör. Hasan BALCI**) geliştirilmiştir.

---

## 🎯 Ne Yapar?

Uygulama gerçek bir fiziksel sensör yerine **akıllı şehir simülasyonu** mantığıyla çalışır. Operatör, ölçüm değerlerini elle girebilir veya **"Sensör Oku"** butonuyla rastgele senaryolar üretebilir.

### 📍 İzlenen 5 İstanbul Alt Geçidi
| Hat Kodu | Alt Geçit |
|---|---|
| `AG-01` | Unkapanı alt geçidi |
| `AG-02` | Yenikapı alt geçidi |
| `AG-03` | Eminönü alt geçidi |
| `AG-04` | Kadıköy rıhtım alt geçidi |
| `AG-05` | Avcılar e-5 alt geçidi |

---

## ⚙️ Temel Özellikler

- **Eşik Tabanlı Risk Analizi (`RiskHesapla`):**
  - **TEHLİKE (Kırmızı):** `Su ≥ 30 cm` veya (`Su ≥ 20 cm` ve `Yağış ≥ 50 mm/saat`)
  - **DİKKAT (Turuncu):** `Su ≥ 15 cm` veya `Yağış ≥ 30 mm/saat`
  - **GÜVENLİ (Yeşil):** `Su < 15 cm` ve `Yağış < 30 mm/saat`
- **Olay Yönelimli ve Döngüsüz Mimari:** Ders kuralları gereği projede `for`, `foreach`, `while`, `do-while` ve `LINQ` kullanılmamıştır. Tüm veriler paralel dizilerde tutulur; KPI sayaçları (`Tehlike`, `Dikkat`, `Güvenli`) döngüsüz toplanır.
- **Akıllı Müdahale ve Uyarı Yönetimi (`Visible` / `Enabled`):**
  - Geçit veya giriş verisi değiştirildiğinde yeniden **Analiz Et** yapılana kadar müdahale butonları pasif kalır.
  - Yol açıkken yalnızca **Yolu Kapat** (`TEHLİKE` durumunda aktif), yol kapalıyken aynı konumda yalnızca **Yolu Aç** (`GÜVENLİ` durumunda aktif) görünür.
  - Yol kapatıldığında **Uyarı Tabelası** ve **Siren** otomatik işaretlenir; yol tekrar açıldığında uyarılar ve ekip yönlendirmesi sıfırlanır.
  - **Ekip Gönder** yalnızca `DİKKAT` veya `TEHLİKE` durumunda ve ekip gönderilmemişken aktiftir.
- **Hata Yönetimi ve Doğrulama:**
  - `try-catch` ile `FormatException` ve `OverflowException` koruması.
  - Boş alan, `NaN` / `Infinity`, negatif sayı ve `0–200` aralık kontrolü.
  - Türkçe Windows sistemlerinde `12.5` girişinin `125` olarak okunmasını önleyen ondalık nokta/virgül kontrolü.
- **Koyu Takip Arayüzü (`Tema.cs`):** İş mantığından ayrılmış koyu karbon-turkuaz tema, canlı su doluluk göstergesi (`0–200 cm`), 5 satırın tamamını kaydırmasız gösteren özet tablo ve saat damgalı işlem kayıt listesi (`ListBox`).

---

## 🖼️ Ekran Görüntüsü

<!-- Ekran görüntüsünü ekranlar/ana-ekran.png olarak ekledikten sonra aşağıdaki yorum işaretini kaldırabilirsiniz: -->
<!-- ![Alt Geçit Yönetim Ana Ekran](ekranlar/ana-ekran.png) -->
> *Ekran görüntüsü eklenecek (`ekranlar/ana-ekran.png`).*

---

## 📂 Proje Yapısı

```text
AltGecisYonetim/
├── Proje/
│   ├── AltGecisYonetim.csproj   # .NET Windows Forms proje dosyası (net11.0-windows)
│   ├── Program.cs               # Uygulama giriş noktası
│   ├── Form1.cs                 # Veri dizileri, risk/öneri kuralları, doğrulama ve olaylar
│   ├── Form1.Designer.cs        # Form düzeni ve kontrol tanımları
│   ├── Form1.resx               # Form kaynak dosyası
│   └── Tema.cs                  # Koyu tema renkleri, fontlar, kontrol ve tablo stilleri
└── README.md
```

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- Windows 10 / 11
- .NET SDK (Windows Desktop destekli) veya Visual Studio

### Çalıştırma
```powershell
git clone https://github.com/mert-root/AltGecisYonetim.git
cd AltGecisYonetim/Proje
dotnet run
```
Veya `Proje/AltGecisYonetim.csproj` dosyasını Visual Studio ile açıp `F5` tuşuna basarak çalıştırabilirsiniz.

### Bağımsız Tek Dosya Release `.exe` Oluşturma
```powershell
dotnet publish AltGecisYonetim.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -o Release
```

---

## 🔮 Gelecek Geliştirmeler (v2.0 Fikirleri)
- Arduino / seri port (COM port) üzerinden gerçek su seviyesi sensörü bağlantısı
- SQLite veya SQL Server ile geçmiş taşkın ve işlem kayıtlarının kalıcı saklanması
- Alt geçitlerin harita üzerinde canlı konum ve renkli durum gösterimi
- `TEHLİKE` anında saha ekiplerine otomatik SMS / mobil bildirim

---

## 🤖 Araç ve Referans Kullanımı
- **Claude:** Proje fikri, planlama, kod incelemesi (hata tespiti), rapor ve sunum yönlendirmesi.
- **Antigravity:** C# WinForms kod üretimi, hata düzeltmeleri ve arayüz teması.
- **Ders Örnek Projesi:** Tema sınıfı yapısı referans alındı; döngü yasağı nedeniyle `foreach` kullanılmadan tüm kontroller `Tema.cs` içinde adıyla tek tek stillendi, renk paleti ve yerleşim özgün olarak oluşturuldu.
