![CI](https://github.com/kdemirwarehouse/YMH219-Translator/actions/workflows/ci.yml/badge.svg)

# YMH219-Translator

Çok dilli çeviri yapan, API kullanan bir Windows Forms uygulaması. Metni 12 dil arasında çevirir, dili otomatik algılayabilir, çeviri geçmişini saklar ve sonucu sesli okur. Çeviri için MyMemory (anahtarsız) kullanılır; isteğe bağlı olarak DeepL Free ve LibreTranslate eklenebilir.

## Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| .NET 10, C# | Tüm proje (Core: `net10.0`, arayüz: `net10.0-windows`) |
| Windows Forms | Masaüstü arayüz |
| `HttpClient` | API istekleri (tek paylaşılan örnek) |
| `async/await` | Arayüzü dondurmadan çeviri ve iptal desteği |
| `System.Text.Json` | API cevaplarını ve geçmiş/ayar dosyalarını okuma-yazma |
| `System.Speech` 9.0.23 (NuGet) | Sesli okuma (Windows konuşma motoru) |
| xunit 2.9.3 (NuGet) | Birim testleri |

Başka NuGet paketi yoktur.

### API tercihi ve anahtarın saklanması

- **MyMemory** varsayılan servistir: anahtar gerektirmez, uygulama kutudan çıktığı gibi çalışır.
- **DeepL Free** isteğe bağlıdır ve API anahtarı ister.
- **LibreTranslate** isteğe bağlıdır (açık kaynak; kendi sunucunuzun adresini girersiniz, sunucu istiyorsa anahtar da).
- Zincir sırası: DeepL (anahtar varsa) → LibreTranslate (adres varsa) → MyMemory. Biri başarısız olursa sıradakine geçilir.
- API anahtarı **kaynak koda yazılmaz**, çünkü repo herkese açıktır; anahtar GitHub'a giderse başkaları kotanızı kullanabilir. Bunun yerine:
  - Anahtar, repoda bulunmayan `ayarlar.local.json` dosyasına yazılır.
  - `.gitignore` bu dosyayı (`ayarlar.local.json`, `*.local.json`) hiç commit'e almaz.
  - Repoda sadece boş şablon olan `ayarlar.ornek.json` bulunur.
  - Derleme sırasında `ayarlar.local.json` varsa çıktı klasörüne kopyalanır, yoksa derleme yine başarılı olur.

## Kurulum ve çalıştırma

Gereksinim: Windows ve [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
git clone https://github.com/kdemirwarehouse/YMH219-Translator.git
cd YMH219-Translator
```

Sonra iki yoldan biri:

- **Visual Studio:** `Translator.slnx` dosyasını açın, başlangıç projesi `Translator.WinForms` olsun, **F5** ile çalıştırın.
- **Komut satırı:** `dotnet run --project src/Translator.WinForms`

### DeepL / LibreTranslate kullanmak (isteğe bağlı)

**Arayüzden:** ana penceredeki **⚙ Ayarlar** düğmesine basıp anahtarı / sunucu adresini girin. Değişiklik hemen geçerli olur ve uygulama klasöründeki `ayarlar.local.json` dosyasına yazılır.

**Dosyadan:**

1. [DeepL API Free](https://www.deepl.com/pro-api) hesabından anahtar alın (LibreTranslate için sunucu adresi yeterlidir).
2. Repo kökündeki `ayarlar.ornek.json` dosyasını kopyalayıp adını `ayarlar.local.json` yapın.
3. İlgili alanları doldurun; kullanmadığınız servisi boş bırakın.
4. Projeyi yeniden derleyip çalıştırın.

```json
{
  "DeepLAnahtari": "buraya-anahtarinizi-yazin",
  "LibreTranslateAdresi": "http://localhost:5000",
  "LibreTranslateAnahtari": "",
  "ZamanAsimiSaniye": 15
}
```

Dosya yoksa ya da bozuksa uygulama varsayılan ayarlarla (yalnızca MyMemory) çalışmaya devam eder.

## Temel özellikler

- 12 dil arasında çeviri: Türkçe, English, Deutsch, Français, Español, Italiano, Português, Русский, العربية, 日本語, 한국어, 中文.
- **Dili otomatik algılama:** kaynak dil olarak "Dili algıla" seçilebilir; algılanan dil sonuçta gösterilir.
- Uzun metinleri otomatik parçalara bölüp sırayla çevirir; gerçek ilerleme ("Parça 2/5") gösterilir.
- Çeviri sürerken arayüz donmaz; istenirse iptal edilebilir.
- Birden çok çeviri servisi (MyMemory, isteğe bağlı DeepL ve LibreTranslate); biri başarısız olursa sıradakine otomatik geçiş (yedekleme).
- Ayarlar ekranı: anahtarlar, sunucu adresi ve zaman aşımı arayüzden girilir, yeniden başlatmaya gerek kalmaz.
- Son seçilen diller bir sonraki açılışta hatırlanır.
- "Diğer çeviriler" listesi (MyMemory önerileri); çift tıklayınca sonuca alınır.
- Diller ve metinler ⇄ ile yer değiştirir; Ctrl+Enter ile çeviri yapılır.
- Çeviri geçmişi (en fazla 200 kayıt, kopya yok): internetsiz geri yükleme, silme, temizleme, `.txt` / `.json` olarak dışa aktarma.
- Sonucu panoya kopyalama ve sesli okuma.
- Hatalar anlaşılır Türkçe mesajlarla gösterilir; uygulama beklenmedik hatada kapanmaz.

## Mimari

```
YMH219-Translator/
├── Translator.slnx
├── ayarlar.ornek.json              (anahtar şablonu; gerçek dosya repoda yok)
├── .github/workflows/ci.yml        (otomatik derleme + test)
├── src/
│   ├── Translator.Core/            (iş mantığı, arayüzden bağımsız)
│   │   ├── Modeller/               Dil, DilListesi, CeviriSonucu, CeviriKaydi
│   │   ├── Hatalar/                HataTuru, CeviriHatasi
│   │   ├── Servisler/              ICeviriServisi, MyMemory, DeepL, LibreTranslate, Parcali, Yedekli, Fabrika
│   │   ├── Metin/                  MetinBolucu
│   │   ├── Ayarlar/                UygulamaAyarlari, AyarOkuyucu
│   │   └── Gecmis/                 GecmisDeposu
│   └── Translator.WinForms/        (sadece arayüz)
│       ├── AnaForm (+ Designer)
│       ├── AyarlarFormu (+ Designer)
│       ├── Seslendirici.cs
│       └── Program.cs
└── tests/Translator.Tests/         (xunit testleri, sahte HTTP/servis ile)
```

Core, WinForms'a bağımlı değildir; arayüz sadece Core'u kullanır. Bağımlılıklar `Program.cs`'te kurulup forma verilir.

### Servis zinciri

```
AnaForm
  └─ ParcaliCeviriServisi        uzun metni parçalar, parçaları sırayla gönderir
       └─ YedekliCeviriServisi   sırayla dener, biri başarısızsa diğerine geçer
            ├─ DeepLCeviriServisi          (yalnızca API anahtarı varsa zincire eklenir)
            ├─ LibreTranslateCeviriServisi (yalnızca sunucu adresi varsa zincire eklenir)
            └─ MyMemoryCeviriServisi
```

Hepsi aynı `ICeviriServisi` arayüzünü uyguladığı için form hangisiyle konuştuğunu bilmek zorunda değildir.

### OOP kavramları

| Sınıf | Gösterdiği kavram |
|---|---|
| `ICeviriServisi` | Arayüz (soyutlama): her servisin uyduğu ortak sözleşme |
| `MyMemoryCeviriServisi`, `DeepLCeviriServisi`, `LibreTranslateCeviriServisi` | Çok biçimlilik: aynı arayüz, farklı gerçekleştirme |
| `ParcaliCeviriServisi` | Decorator: başka bir servisi sarıp üzerine parçalama özelliği ekler |
| `YedekliCeviriServisi` | Composite: birden çok servisi tek servis gibi gösterir |
| `CeviriHatasi` + `HataTuru` | Kalıtım (`Exception`) ve hataya tür bilgisi ekleme |
| `GecmisDeposu`, `AyarOkuyucu`, `Seslendirici` | Kapsülleme: dosya/ses işleri sınıfın içinde, form sadece metotları çağırır |
| `Dil`, `CeviriSonucu` | `record`: değişmez veri modelleri |
| `CeviriServisiFabrikasi` | Nesne üretimini tek yerde toplama (factory) |
| `AnaForm` | Servisler constructor ile verilir (bağımlılık enjeksiyonu, kütüphanesiz) |

## Hata durumları

| Durum | Kullanıcıya gösterilen |
|---|---|
| Boş metin | "Çevrilecek bir metin yazın." (durum çubuğu, istek atılmaz) |
| Kaynak ve hedef dil aynı | "Kaynak ve hedef dil aynı olamaz." (istek atılmaz) |
| İnternet yok (istek öncesi kontrol) | "İnternet bağlantısı yok. Bağlantınızı kontrol edip tekrar deneyin." + Tekrar dene |
| Bağlantı istek sırasında koptu | "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin." + Tekrar dene |
| Zaman aşımı | "Çeviri servisi zamanında cevap vermedi." + Tekrar dene |
| Günlük kota doldu | "Günlük çeviri kotası doldu. Daha sonra tekrar deneyin." |
| Servis hatası (4xx/5xx), geçersiz DeepL anahtarı | Servise özel mesaj + Tekrar dene (DeepL hata verirse önce MyMemory denenir) |
| Bozuk/beklenmeyen API cevabı | "Çeviri servisinden beklenmeyen bir cevap geldi." + Tekrar dene |
| Kullanıcı iptal etti | "Çeviri iptal edildi." (hata sayılmaz) |
| Bozuk geçmiş dosyası | Geçmiş boş açılır, bozuk dosya `gecmis.bozuk.json` olarak yedeklenir |
| Beklenmeyen hata | Genel mesaj; uygulama kapanmaz, ayrıntı `hata.log`'a yazılır |
| Dil için ses yüklü değil | Durum çubuğunda ses ekleme yönergesi; varsayılan sesle okunur |

Hata mesajları sonuç alanının üstünde kırmızı şeritte gösterilir (MessageBox kullanılmaz).

## Ekran görüntüleri

| Çeviri | Çevrimdışı durum | Geçmiş |
|---|---|---|
| ![Çeviri](docs/screenshots/ceviri.png) | ![Çevrimdışı](docs/screenshots/cevrimdisi.png) | ![Geçmiş](docs/screenshots/gecmis.png) |

**Uzun metin (500 bayt sınırı aşılıyor):** 10.311 baytlık metin 29 parçaya bölünüp sırayla çevriliyor. İstek sürerken arayüz donmuyor, İptal butonu aktif, ilerleme durum çubuğunda görünüyor.


![Uzun metin parça parça çevriliyor](docs/screenshots/uzun-metin.png)

## Testler

```
dotnet test
```

Testler gerçek internete çıkmaz; HTTP cevapları `SahteHandler` ile, servisler `SahteServis` ile taklit edilir. Kapsam:

- **MyMemory / DeepL / LibreTranslate:** başarılı cevap, `responseStatus` sayı ve metin olarak, alternatifler, HTML entity çözme, hata eşlemeleri (bağlantı yok, 429, 403, 456, bozuk JSON), geçersiz girdide istek atılmaması.
- **Dil algılama:** `detectedLanguage` (`en-GB`, `en`), alan yoksa `null`, hedefte "Dili algıla" seçilirse hata, DeepL dil kodu eşlemesi.
- **MetinBolucu:** kısa metin tek parça, tüm parçalar ≤ 450 bayt, birleşince orijinal metin, Türkçe ve emoji gibi çok baytlı karakterler, boşluksuz uzun kelime.
- **ParcaliCeviriServisi:** parçaların sırayla gidip birleşmesi, ilerleme bildirimi, algılanan dilin sonraki parçalara aktarılması.
- **YedekliCeviriServisi:** hangi hatada sıradaki servise geçilir, hangi hatada (bağlantı yok, iptal) geçilmez, hepsi başarısızsa son hata.
- **AyarOkuyucu:** dosya yok / bozuk JSON / geçerli dosya, kaydedip geri okuma, yazılamayan yol.
- **GecmisDeposu:** sıralama, kopya önleme, 200 sınırı, bozuk dosya yedeği, silme, dışa aktarma.
- **Fabrika:** anahtara göre doğru servis zinciri.

Her push'ta aynı derleme ve testler GitHub Actions ile otomatik çalışır.

## Öğrenci

Abdulkadir Demir — 240541007 · YMH219 Nesne Tabanlı Programlama · Ek Ödev 8
