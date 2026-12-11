# Sözlü Hazırlık Notları

Kısa çalışma notu: her sınıf "ne yapar, neden böyle" ve sık sorulacak sorular. Kod ile birlikte okunmalı.

## Büyük resim

Kullanıcı Çevir'e basar → `AnaForm` metni `ParcaliCeviriServisi`'ne verir → o, metni parçalayıp `YedekliCeviriServisi`'ne gönderir → o, sırayla DeepL (anahtar varsa), LibreTranslate (adres varsa) ve MyMemory'yi dener → sonuç `CeviriSonucu` olarak formun ekranına ve geçmişe gider. İş mantığı `Translator.Core`'dadır, form sadece ekranı yönetir.

## Sınıflar

**Modeller**
- `Dil` (record): dil kodu (`tr`) ve görünen ad. `ToString()` adı döndürür; böylece ComboBox'ta ad görünür. `Dil.Otomatik` "Dili algıla" için özel değerdir. Record seçtim çünkü değişmez bir veri ve eşitlik değere göre.
- `DilListesi`: hazır 12 dilin listesi. `Tumu` (başında Otomatik var) kaynak kutusu, `HedefDiller` hedef kutusu içindir. `KoddanBul` `en-GB` gibi bölgeli kodu da `en`'e eşler, çünkü API'ler dili böyle bildirebilir.
- `CeviriSonucu` (record): bir çevirinin tüm çıktısı: metinler, diller, hangi servis çevirdi, eşleşme oranı, alternatifler, algılanan dil. Tek nesnede taşımak metot imzalarını sade tutar.
- `CeviriKaydi`: geçmiş satırı. JSON'a yazılacağı için basit özellikli bir sınıf.

**Hatalar**
- `HataTuru` (enum): hata çeşitleri (bağlantı yok, zaman aşımı, kota...). Arayüz ve yedekleyici mesaj metnine bakmak yerine bu türe göre karar verir.
- `CeviriHatasi : Exception`: `Tur` taşır, `Message` kullanıcıya gösterilecek Türkçe metindir. Servisler her teknik hatayı buna çevirir; böylece üst katmanlar `HttpRequestException`, `JsonException` gibi ayrıntıları bilmek zorunda kalmaz.

**Servisler**
- `ICeviriServisi`: tek metotlu sözleşme (`CevirAsync`). Bkz. aşağıdaki soru.
- `MyMemoryCeviriServisi`: GET isteği atar, JSON'u çözer, hataları `CeviriHatasi`'na çevirir. Girdi hatalıysa (boş, aynı dil, 500 bayttan uzun) hiç istek atmaz. `HttpClient` constructor'dan gelir.
- `DeepLCeviriServisi`: POST isteği, anahtar `Authorization` başlığında. Dil kodlarını DeepL biçimine çevirir (hedefte `EN-US`, `PT-PT`). Desteklenmeyen dilde `GecersizGirdi` verir ki yedekleyici diğer servise geçsin.
- `ParcaliCeviriServisi` (decorator): başka bir `ICeviriServisi`'ni sarar. Uzun metni böler, parçaları sırayla gönderir, sonuçları birleştirir. Parça başındaki/sonundaki boşluk ve satır sonlarını API'ye göndermez ama sonuca geri koyar.
- `YedekliCeviriServisi` (composite): servis listesini tek servis gibi gösterir. İnternet yoksa (`BaglantiYok`) ve iptalde diğerini denemez, çünkü anlamsız; diğer hatalarda sıradakine geçer.
- `LibreTranslateCeviriServisi`: açık kaynak LibreTranslate sunucusuna POST atar (`q`, `source`, `target`, isteğe bağlı `api_key`). Üçüncü bir `ICeviriServisi` gerçekleştirmesidir: yeni servis eklemek mevcut sınıflara dokunmadan mümkün oldu, bu arayüzün kazancıdır. Çince için `zh` kodunu kullanır.
- `CeviriServisiFabrikasi`: ayarlara bakıp zinciri kurar. Tek `HttpClient` burada oluşur. DeepL anahtarı ya da LibreTranslate adresi yoksa/geçersizse o servis hiç oluşturulmaz. Ayarlar değişince form bu fabrikayı yeniden çağırıp zinciri tazeler.

**Diğer Core sınıfları**
- `MetinBolucu` (static): UTF-8 bayta göre böler: önce cümle, sonra kelime, sonra karakter. `Rune` kullandığı için `ğ` veya emoji ortadan bölünmez. Parçalar birleşince metin birebir aynıdır.
- `UygulamaAyarlari` / `AyarOkuyucu`: `ayarlar.local.json`'ı okur ve yazar. `Oku` dosya yoksa ya da bozuksa varsayılan döner, asla exception fırlatmaz (ayar yüzünden uygulama açılmamamalı). `Kaydet` başarıyı `bool` ile bildirir. Son seçilen diller de bu dosyada tutulur.
- `GecmisDeposu`: geçmişi JSON dosyasında tutar. En fazla 200 kayıt, aynı metin + dil çifti tekrar gelirse kopya yerine öne alır. Dosya yolu dışarıdan geldiği için testte geçici klasör kullanılır. Önce `.tmp` dosyasına yazıp taşır; yazarken kapanırsa eski dosya bozulmaz.

**WinForms**
- `AyarlarFormu`: anahtar, sunucu adresi ve zaman aşımını alıp doğrulayan pencere. Asıl ayarların kopyası üzerinde çalışır, Vazgeç denirse hiçbir şey bozulmaz; dosyaya yazmayı kendisi yapmaz.
- `AnaForm`: sadece arayüz. Servisleri kendisi üretmez, constructor'dan alır. Çeviri `async` çalışır, iptal `CancellationTokenSource` iledir.
- `Seslendirici`: `SpeechSynthesizer`'ı sarmalar (kapsülleme), hedef dile uygun kurulu ses arar. `IDisposable` çünkü sentezleyici sistem kaynağı tutar.
- `Program`: ayarları okur, servis zincirini ve geçmiş deposunu kurar, forma verir. Yakalanmamış hatalar için son çare yakalayıcıları da burada.

**Testler**
- `SahteHandler`: `HttpMessageHandler`'dan türeyen sahte handler; gerçek internete çıkmadan cevap/hata üretir ve istek sayısını sayar.
- `SahteServis`: sahte `ICeviriServisi`; decorator ve composite'i izole test etmeyi sağlar. Bunu mümkün kılan şey arayüz.

## Sık sorulan sorular

**async/await olmasa ne olurdu, form neden donmuyor?**
Windows Forms tek bir arayüz iş parçacığı kullanır; hem çizim hem tıklamalar orada çalışır. Ağ isteğini bu iş parçacığında bekleyerek (`.Result` gibi) yapsaydık, cevap gelene kadar form hiçbir şeye yanıt vermez, "Yanıt vermiyor" olurdu; İptal düğmesi bile çalışmazdı. `await` ise cevap beklenirken arayüz iş parçacığını serbest bırakır, cevap gelince kaldığı yerden yine arayüz iş parçacığında devam eder; bu yüzden kontrolleri doğrudan güncelleyebiliriz.

**HttpClient neden her istekte new'lenmiyor?**
Her `HttpClient` kendi bağlantı havuzunu açar. Sürekli yenisini üretmek soketleri tüketir (kapatılan bağlantılar bir süre sistemde asılı kalır) ve yavaşlatır. Bu yüzden `CeviriServisiFabrikasi` tek bir örnek oluşturur ve servisler onu paylaşır. Ayrıca dışarıdan verildiği için testte sahte handler'lı `HttpClient` verebiliyoruz. DeepL anahtarı paylaşılan istemcinin varsayılan başlığına değil, sadece o isteğe yazılır.

**JSON nasıl çözülüyor, `responseStatus` neden iki türde okunuyor?**
`System.Text.Json` ile `JsonDocument.Parse` kullanılır; `TryGetProperty` ile alanlar tek tek aranır. Alan yoksa ya da JSON bozuksa `GecersizCevap` hatası verilir. MyMemory `responseStatus` değerini normalde sayı (`200`) olarak döndürür ama bazı hata cevaplarında metin (`"403"`) olarak döndürebilir. Sadece birini bekleseydik beklenmedik cevapta çözümleme patlardı. Bu yüzden `JsonValueKind`'a bakıp sayıysa doğrudan, metinse `int.TryParse` ile okuyoruz. Aynısı `match` alanı için de geçerli.

**İnternet yokken hangi exception oluşuyor, nerede yakalanıyor?**
`HttpClient.GetAsync` bağlanamazsa `HttpRequestException` fırlatır. `MyMemoryCeviriServisi.CevirAsync` içinde yakalanıp `CeviriHatasi(HataTuru.BaglantiYok, ...)` olarak yeniden fırlatılır (DeepL'de de aynı). `YedekliCeviriServisi` bu türde diğer servisi denemeden hatayı yukarı iletir. `AnaForm.CevirAsync` `CeviriHatasi`'ni yakalayıp kırmızı hata şeridini ve "Tekrar dene" düğmesini gösterir. Ayrıca istek atmadan önce `NetworkInterface.GetIsNetworkAvailable()` ile hızlı bir kontrol yapılır; ama bağlantı istek sırasında koparsa yukarıdaki yol devreye girer. Zaman aşımında farklı bir exception olur: `TaskCanceledException`; kullanıcı iptal etmediyse `ZamanAsimi`, ettiyse `Iptal` sayılır.

**`ICeviriServisi` arayüzü neden var?**
- *Çok biçimlilik:* form ve decorator/composite, konuştukları servisin MyMemory mi DeepL mi olduğunu bilmez; yeni bir servis eklemek sadece yeni bir sınıf yazmaktır.
- *Test edilebilirlik:* `SahteServis` ile gerçek API olmadan `ParcaliCeviriServisi` ve `YedekliCeviriServisi` test edilir.
- *Yedekleme:* aynı arayüzü uyguladıkları için servisler bir listeye konup sırayla denenebilir.

**Decorator ve composite fikri nedir?**
*Decorator:* bir nesneyi aynı arayüzle sarıp üzerine özellik eklemek. `ParcaliCeviriServisi` de bir `ICeviriServisi`'dir ama içindeki servisi çağırmadan önce metni parçalar, sonra sonuçları birleştirir; iç servis bundan habersizdir. *Composite:* birden çok nesneyi tek nesne gibi göstermek. `YedekliCeviriServisi` bir servis listesini tutar, dışarıdan tek servis gibi görünür; içeride sırayla dener.

**API anahtarı neden koda yazılmadı?**
Repo herkese açık; koda yazılan anahtar GitHub geçmişinde sonsuza kadar kalır ve başkaları kotamızı kullanabilir (silmek de yetmez, commit geçmişinde durur). Bu yüzden anahtar `ayarlar.local.json`'da tutulur, `.gitignore` bu dosyayı repoya almaz, repoda sadece boş şablon `ayarlar.ornek.json` vardır.

**500 bayt sınırı nedir, nasıl aşıldı?**
MyMemory tek istekte en fazla 500 bayt (karakter değil, UTF-8 bayt) kabul eder. Türkçe `ğ`, `ş` 2 bayt, emoji 4 bayt tuttuğu için karakter sayısı yanıltır. `MyMemoryCeviriServisi` 500 bayttan uzun metni reddeder; uzun metni `MetinBolucu` 450 baytlık (güvenlik payıyla) parçalara bölerek `ParcaliCeviriServisi` sırayla gönderir ve sonuçları birleştirir. Parçalar paralel değil sırayla gönderilir ki ücretsiz servis yorulmasın.

**Dil algılama nasıl çalışıyor (autodetect, detectedLanguage)?**
Kaynak dil olarak `Dil.Otomatik` (kod `autodetect`) seçilir; hedefte seçilemez. MyMemory'ye `langpair=autodetect|tr` gönderilir ve cevaptaki `responseData.detectedLanguage` alanı okunur (varsa; yoksa `null`, hata değil). `en-GB` gibi kodlar `DilListesi.KoddanBul` ile `English`'e eşlenir. DeepL'de `source_lang` hiç gönderilmez, cevaptaki `detected_source_language` okunur. Sonuçtaki `AlgilananDil` ekranda gösterilir. Uzun metinde ilk parçanın algıladığı dil sonraki parçalara kaynak olarak verilir; böylece her parça farklı bir dil bulmaz. Algılanan dil hedefle aynıysa sonuç yine döner, arayüz "Metin zaten hedef dilde görünüyor" der.

**CI nedir, bu projede ne yapıyor?**
CI (Continuous Integration, sürekli entegrasyon), her değişiklikte kodun otomatik olarak derlenip test edilmesidir. Bu projede `.github/workflows/ci.yml` her `main` push'unda ve pull request'te bir Windows sunucusunda .NET 10 kurar, `dotnet restore`, `dotnet build -c Release` ve `dotnet test -c Release` çalıştırır. Testler gerçek internete çıkmadığı için sonuç ağa bağlı değildir. Windows sunucusu gerekir çünkü WinForms projesi sadece Windows'ta derlenir. README'deki rozet son çalışmanın durumunu gösterir; sonuç sadece "benim bilgisayarımda çalışıyor" olmadığını kanıtlar.
