# YMH219 - Speech-to-Text ve Text-to-Speech Uygulaması

Ses ile metin arasında iki yönlü dönüşüm yapan bir Windows Forms uygulaması:

- **Text-to-Speech:** Kullanıcının yazdığı metni seçilen sesle (Türkçe dahil) sesli okur.
- **Speech-to-Text:** Mikrofondan alınan konuşmayı metne dönüştürür ve zaman damgasıyla listeler.

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 10, Windows Forms
- **System.Speech** (NuGet): Windows Speech API
  - `SpeechSynthesizer`: metin okuma
  - `SpeechRecognitionEngine` + `DictationGrammar`: konuşma tanıma (serbest dikte)

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/Akif099/YMH219-SpeechApp.git
   ```
2. `SpeechApp.csproj` dosyasını **Visual Studio 2022 veya üzeri** ile açın (.NET 10 SDK gereklidir).
3. **F5** ile çalıştırın.

Gereksinimler: Windows, hoparlör/kulaklık ve mikrofon. Mikrofonun Windows'ta varsayılan kayıt cihazı olması, sessize alınmamış olması ve gizlilik ayarlarında mikrofon izninin açık olması gerekir.

## Özellikler

**Text-to-Speech (sol bölüm)**
- Bilgisayarda yüklü sesler listelenir; Türkçe ses (ör. *Microsoft Tolga*) varsa otomatik seçilir.
- **Hız** ayarı (-10 ile 10 arası).
- **Başlat / Duraklat-Devam / Durdur / Temizle** işlevleri.
- Okuma arka planda (`SpeakAsync`) yapılır; arayüz donmaz.
- Durum göstergesi: **● Okunuyor / ● Duraklatıldı / ● Hazır**. Butonlar duruma göre etkin/pasif olur.

**Speech-to-Text (sağ bölüm)**
- Bilgisayarda yüklü tanıma dilleri listelenir.
- **Dinle / Durdur / Temizle** işlevleri; durdurulana kadar sürekli dinler (`RecognizeAsync`).
- Tanınan konuşma metin alanına eklenir ve **zaman damgasıyla** ayrıca listelenir.
- Mikrofon ses düzeyi çubuğu (Timer ile saniyede 10 kez okunur).
- Sonuçlar `.txt` dosyasına kaydedilebilir.
- Durum göstergesi: **● Dinleniyor / ● Dinlemiyor**.

**Hata yönetimi**
- Mikrofon bulunamaz veya kullanılamazsa, seçilen dil için tanıyıcı yüklü değilse ya da bilgisayarda hiç ses/tanıyıcı yoksa uygulama çökmez; kullanıcıya anlaşılır bir mesaj gösterilir.
- Boş metin okutulmaya çalışılırsa uyarı verilir.
- Tanıma motoru olayları arka plan iş parçacığından gelir; arayüz güncellemeleri `Invoke` ile UI iş parçacığına aktarılır.
- Pencere kapanırken okuma/dinleme durdurulur ve kaynaklar serbest bırakılır (`Dispose`).

## Nesne Tabanlı Tasarım

| Sınıf | Görevi |
|---|---|
| `SesliOkuyucu` | `SpeechSynthesizer`'ı sarmalar: ses listesi/seçimi, hız, okuma, duraklatma/devam, durdurma. Durum değişikliğini `DurumDegisti` olayıyla bildirir. |
| `OkumaDurumu` | `Hazir`, `Okuyor`, `Duraklatildi` durumları (enum). |
| `KonusmaTaniyici` | `SpeechRecognitionEngine`'i sarmalar: yüklü dilleri bulma, mikrofonu bağlama, dinlemeyi başlatma/durdurma. Tanınan metni `MetinTanindi` olayıyla bildirir. |
| `Form1` | Yalnızca arayüz: iki sınıfı kullanır, olaylara abone olur ve sonuçları gösterir. |

## Ekran Görüntüleri

**Metin okuma duraklatılmışken dinleme ve zaman damgalı sonuçlar:**

![Okuma ve dinleme](screenshots/1-okuma-ve-dinleme.png)

**İşlemler durdurulduktan sonra:**

![Sonuçlar](screenshots/2-sonuclar.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- `System.Speech` Windows'un yerel (çevrimdışı) konuşma tanıyıcısını kullanır. Microsoft bu tanıyıcıyı **Türkçe için sunmaz**; bu bilgisayarda yalnızca **İngilizce (en-US)** tanıyıcı bulunduğu için konuşma tanıma İngilizce yapılır. Metin okuma ise Türkçe sesle çalışır.
- Yerel tanıyıcının doğruluğu sınırlıdır; özellikle kısa ifadelerde ve aksanlı konuşmada yanlış tanıma olabilir. Yavaş ve net konuşmak, mikrofon düzeyini yükseltmek sonucu iyileştirir.
- Mikrofon ses düzeyi çubuğu motorun bildirdiği düzeye bağlıdır; bazı cihazlarda düzensiz hareket edebilir.
- Uygulama yalnızca Windows'ta çalışır.
- Geliştirme fikri: Türkçe ve daha doğru tanıma için bulut tabanlı bir konuşma servisi (ör. Azure Speech) kullanılabilir.

## Geliştirici

- **Ad Soyad:** Ahmet Akif Yılmaz
- **Öğrenci No:** 250542011
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
