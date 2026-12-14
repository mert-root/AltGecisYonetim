# Alt Geçit Yönetim (AltGecisYonetim)

İstanbul’daki beş alt geçitte (Unkapanı, Yenikapı, Eminönü, Kadıköy Rıhtım ve Avcılar E-5) yaşanabilecek su baskını riskini izlemek ve saha müdahalesini hızlandırmak amacıyla **C# Windows Forms** ile geliştirilmiş masaüstü takip ve karar destek uygulamasıdır.

Bu proje, **Doğuş Üniversitesi Meslek Yüksekokulu – Bilgisayar Programcılığı Programı** bünyesindeki **Görsel Programlama** dersi kapsamında hazırlanmıştır.

## Özellikler

- **Anlık Durum Özeti (KPI):** Tehlike, dikkat ve güvenli durumdaki alt geçit sayılarının üst kartlarda anlık takibi.
- **Sensör Ölçüm Girişi ve Simülasyon:** Bölge/hat kodu, su seviyesi (cm), yağış şiddeti (mm/saat) ve trafik yoğunluğu girişi; ayrıca *"Sensör Oku"* ile rastgele ölçüm üretme.
- **Otomatik Risk Analizi:**
  - **TEHLİKE:** Su seviyesi `>= 30 cm` veya (`Su >= 20 cm` ve `Yağış >= 50 mm/saat`)
  - **DİKKAT:** Su seviyesi `>= 15 cm` veya `Yağış >= 30 mm/saat`
  - **GÜVENLİ:** Eşik değerlerin altı
- **Saha Müdahale Yönetimi:** Risk durumuna göre yolu trafiğe kapatma/açma, uyarı tabelası ve siren kontrolü, müdahale ekibi yönlendirme ve durum önerisi.
- **Toplu Geçit Tablosu ve İşlem Kayıtları:** Tüm geçitlerin güncel verilerini tek tabloda görüntüleme ve yapılan işlemlerin saat damgalı kaydı.

## Proje Yapısı

- `Program.cs` – Uygulama başlangıç noktası
- `Form1.cs` – Risk hesaplama, olay yönetimi ve veri doğrulama mantığı
- `Form1.Designer.cs` – Form bileşenleri ve arayüz yerleşimi
- `Tema.cs` – Koyu tema renk paleti, kontrol stilleri ve tablo biçimlendirmesi

## Kullanılan Teknolojiler

- C# / .NET Windows Forms (WinForms)
- Visual Studio 2022

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza indirin veya klonlayın:
   ```bash
   git clone [https://github.com/mert-root/AltGecisYonetim.git](https://github.com/mert-root/AltGecisYonetim.git)
