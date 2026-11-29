# YMH219-SpeechApp

Windows Forms ile geliştirilmiş, metni sese (Text-to-Speech) ve mikrofondan alınan konuşmayı metne (Speech-to-Text) dönüştüren bir masaüstü uygulamasıdır.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms
- NuGet paketi: **System.Speech** (11.0.0) — `SpeechSynthesizer` ve `SpeechRecognitionEngine`
- Visual Studio, Git ve GitHub

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/amr-mohammed-dev/YMH219-SpeechApp.git`
2. `YMH219-SpeechApp.slnx` dosyasını Visual Studio ile açın (NuGet paketi otomatik geri yüklenir).
3. **Start (▶)** düğmesine basarak çalıştırın.
4. Metin → Ses için **Metni Oku**, Ses → Metin için **Dinlemeyi Başlat** düğmesini kullanın.

Konuşma tanıma için çalışan bir mikrofon ve Windows'ta yüklü bir konuşma tanıma dili gereklidir.

## Temel Özellikler

- Metin kutusundaki yazıyı sesli okuma (Metni Oku)
- Okumayı duraklatma, devam ettirme ve durdurma
- Mikrofondan alınan konuşmayı zaman damgasıyla metne aktarma
- Başlat / Durdur / Temizle işlevleri
- Arayüzde aktif işlemi gösteren durum etiketi
- Mikrofon, ses aygıtı veya tanıma dili bulunamadığında anlaşılır hata mesajı

## Ekran Görüntüleri

![Konuşmayı metne çevirme](screenshot1.png)

![Metni sese çevirme](screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Konuşma tanıma, Windows'ta yüklü dillerle çalışır; Türkçe yüklü değilse İngilizce kullanılır ve doğruluk düşebilir.
- Ses hızı veya ses seçimi ayarı yoktur.

## Öğrenci Bilgileri

**Ad Soyad:** Amr Mohammed

**Öğrenci Numarası:** 240541612
