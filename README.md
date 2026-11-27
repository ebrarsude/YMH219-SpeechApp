# YMH219-SpeechApp

**Ses Stüdyosu**: metinle ses arasında iki yönlü dönüşüm yapan bir Windows Forms uygulaması. Yazılan ya da `.txt` dosyasından açılan metin seçilen Windows sesiyle okunur (Text-to-Speech); mikrofona söylenenler yazıya dökülür ve zaman damgasıyla listelenir (Speech-to-Text). Uygulamanın her anında hangi işlemin etkin olduğu sol menüdeki renkli rozette görünür.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 10, Windows Forms
- [System.Speech](https://www.nuget.org/packages/System.Speech/) 10.0.15: Windows'un konuşma altyapısını (SAPI) kullanan .NET kitaplığı
  - `SpeechSynthesizer`: ses listesi, hız, ses düzeyi, eşzamansız okuma, duraklatma/sürdürme, kelime kelime ilerleme olayı
  - `SpeechRecognitionEngine` + `DictationGrammar`: varsayılan mikrofondan serbest konuşma (dikte) tanıma
- İki ana bölüm ayrı `UserControl` olarak yazılmıştır; durum rozeti ve mikrofon düzeyi göstergesi kendi çizdiği özel denetimlerdir.

## Gereksinimler

- Windows ve Visual Studio 2022 veya üstü (".NET masaüstü geliştirme" iş yükü, .NET 10 SDK)
- Okuma için hoparlör veya kulaklık ve Windows'ta yüklü en az bir okuma sesi (Türkçe Windows'ta genellikle *Microsoft Tolga Desktop* bulunur)
- Tanıma için mikrofon ve Windows'ta yüklü bir masaüstü konuşma tanıma motoru

**Türkçe tanıma hakkında:** Windows'un System.Speech ile kullanılan masaüstü tanıma motoru Türkçeyi desteklemez; tanıma, yüklü dillerden biriyle (çoğunlukla İngilizce - ABD) yapılır. Listede tanıma dili yoksa **Ayarlar > Saat ve dil > Dil ve bölge** bölümünden İngilizce (ABD) dilini *Konuşma tanıma* özelliğiyle ekleyin. Microsoft, eski *Windows Konuşma Tanıma* uygulamasını Windows 11'in yeni sürümlerinden kaldırmıştır; tanıma motoru çoğu sistemde bulunsa da bazı bilgisayarlarda yüklü olmayabilir. Bu durumda uygulama kapanmaz, panelde ne yapılması gerektiğini anlatan bir uyarı gösterir.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADI/YMH219-SpeechApp.git
   ```
2. `YMH219-SpeechApp.sln` dosyasını Visual Studio ile açın.
3. NuGet paketi ilk derlemede kendiliğinden geri yüklenir. Yüklenmezse çözüme sağ tıklayıp **NuGet Paketlerini Geri Yükle** (*Restore NuGet Packages*) seçin.
4. **F5** ile çalıştırın.

## Kullanım

Sol menüden iki bölüm arasında geçilir (**Ctrl+1** / **Ctrl+2**). Okuma ile dinleme aynı anda yapılamaz; biri sürerken diğerinin başlatma düğmesi kapalıdır ve nedeni altta yazar.

**Metni Seslendir**

1. **Ses** listesinden bir ses seçin (Türkçe sesler listenin başındadır). **Hız** (-10 … +10) ve **Ses düzeyi** (%0 … %100) çubuklarını ayarlayın.
2. Metni yazın ya da **Dosyadan Aç…** ile bir `.txt` dosyası açın.
3. **▶ Oku** (veya **Ctrl+Enter**) okumayı başlatır. O anda okunan kelime sarıyla işaretlenir; alttaki çubuk ve *Kelime 12 / 37* yazısı ilerlemeyi gösterir.
4. **❚❚ Duraklat** okumayı bekletir, aynı düğme **▶ Devam Et**'e dönüşür. **■ Durdur** (veya **Esc**) okumayı sonlandırır.
5. **Temizle** metin alanını boşaltır.

**Sesi Yazıya Dök**

1. **Tanıma dili** listesinden yüklü bir motor seçin; altındaki not hangi dilde konuşulması gerektiğini söyler.
2. **● Dinlemeyi Başlat**'a basıp konuşun. Mikrofon göstergesi ses düzeyini, *Algılanan:* satırı motorun o anki tahminini gösterir.
3. Tanınan her cümle soldaki metne eklenir ve sağdaki tabloya saat ve güven yüzdesiyle yazılır (güveni %50'nin altında olanlar soluk gösterilir). Metin elle düzeltilebilir.
4. **■ Durdur** dinlemeyi bitirir.
5. **Kaydet (.txt)…** metni dosyaya yazar. **Zaman damgalarıyla kaydet** işaretliyse tablodaki kayıtlar saatleriyle kaydedilir.
6. **Seslendirmeye Aktar →** yazıya dökülen metni okunmak üzere seslendirme bölümüne taşır.

Zaman damgalı kayıt dosyası örneği:

```text
YMH219 SpeechApp - Konuşma Tanıma Kaydı
Tanıma dili : English (United States)  ·  en-US
Kayıt       : 27.11.2026 15:51:48
--------------------------------------------------
[27.11.2026 15:51:47] Hello everyone, this is a speech test.  (güven %93)
[27.11.2026 15:51:47] The weather is really nice today.  (güven %88)
[27.11.2026 15:51:47] Please save this text to a file.  (güven %41)
--------------------------------------------------
Toplam 3 ifade
```

## Özellikler

**Asgari gereksinimler**

- Text-to-Speech: `RichTextBox` içindeki metin sesli okunur.
- **Oku**, **Duraklat / Devam Et**, **Durdur** ve **Temizle** işlevleri.
- Speech-to-Text: mikrofondan alınan konuşma metin alanına aktarılır.
- Mikrofona, ses çıkışına veya konuşma servisine erişilemediğinde anlaşılır, ne yapılacağını söyleyen hata mesajı; uygulama kapanmaz (bkz. *Hata Yönetimi*).
- Etkin işlem açıkça gösterilir: sol menüdeki rozet (*HAZIR*, *OKUNUYOR*, *DURAKLATILDI*, *DİNLENİYOR*) renk ve hareketli simgeyle, pencere başlığı ve durum çubuğu da yazıyla bildirir.

**İsteğe bağlı geliştirmeler**

- Ses seçimi, okuma hızı ve ses düzeyi ayarı.
- Dönüştürülen metni `.txt` dosyasına kaydetme (düz metin veya zaman damgalı kayıt).
- Tanıma sonuçlarının saat ve güven yüzdesiyle listelenmesi.

**Ek ayrıntılar**

- Okunan kelimenin metin içinde vurgulanması ve kelime sayısıyla ilerleme göstergesi.
- `.txt` dosyasından okunacak metin açma.
- Mikrofon ses düzeyi göstergesi ve konuşma sürerken motorun geçici tahmini.
- Yazıya dökülen metni tek tıkla okutma (iki yönlü dönüşüm).
- Klavye kısayolları: Ctrl+1 / Ctrl+2, Ctrl+Enter, Esc.

## Hata Yönetimi

| Durum | Uygulamanın davranışı |
|---|---|
| Konuşma servisi açılamıyor / ses çıkışı yok | Seslendirme bölümünde turuncu uyarı, düğmeler kapalı; diğer bölüm çalışmaya devam eder |
| Etkin okuma sesi yok | Ses eklemenin yolunu anlatan uyarı |
| Seçilen ses kullanılamıyor | "Ses seçilemedi" uyarısı; başka bir ses seçilebilir |
| Okunacak metin boş | "Metin boş" bilgisi, metin alanına odaklanılır |
| Okuma sırasında ses aygıtı çıkarıldı | "Okuma tamamlanamadı" hatası, durum *HAZIR*'a döner |
| Yüklü tanıma motoru yok | Tanıma bölümünde dil ekleme adımlarını anlatan uyarı |
| Mikrofon yok, devre dışı ya da izin kapalı | "Dinleme başlatılamadı": takılı mı, varsayılan aygıt mı, gizlilik izni açık mı diye denetlenecek adımlar |
| Dinlerken mikrofon çıkarıldı / ses gelmiyor | "Dinleme durdu" uyarısı, durum *HAZIR*'a döner |
| Konuşma anlaşılamadı | *Algılanan:* satırında "anlaşılamadı, tekrar deneyin" |
| Dosya açılamıyor / kaydedilemiyor | Ayrıntılı hata mesajı, ekrandaki metin korunur |

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `Seslendirici` | `SpeechSynthesizer`'ı sarar: sesler, hız, ses düzeyi, oku, duraklat, devam et, durdur; olayları arayüz iş parçacığında yayınlar |
| `KonusmaDinleyici` | `SpeechRecognitionEngine`'i sarar: tanıma dilleri, dinlemeyi başlat/durdur, tanınan ifade, tahmin ve ses düzeyi olayları |
| `IslemYoneticisi` | Etkin işlemi (`IslemDurumu`) tek yerde tutar, okuma ile dinlemenin çakışmasını önler |
| `IslemDurumu` | Hazır, Okunuyor, Duraklatıldı, Dinleniyor |
| `SesSecenegi` / `TanimaDiliSecenegi` | Listelerde gösterilen okuma sesi ve tanıma motoru |
| `TaninanIfade` | Tanınan tek bir ifade: zaman, metin, güven |
| `MetinAnalizi` | Kelime sayısı ve okunan kelimenin sırası |
| `MetinDosyasi` | `.txt` okuma/yazma ve zaman damgalı kayıt metni |
| `KonusmaHatasi` / `KonusmaServisiException` | Teknik hataları kullanıcıya gösterilecek Türkçe açıklamalara çevirir |
| `KelimeOkunuyorEventArgs`, `OkumaBittiEventArgs`, `DinlemeBittiEventArgs` | Servislerin olay bilgileri |
| `SeslendirmePaneli` / `YaziyaDokmePaneli` | İki bölümün arayüzü (`UserControl`) |
| `DurumRozeti` / `SesDuzeyiGostergesi` | Etkin işlem rozeti ve mikrofon düzeyi göstergesi (özel çizimli denetimler) |
| `AnaForm` | Sol menü, bölümler arası geçiş, durum çubuğu |

## Ekran Görüntüleri

![Metin okunurken: etkin işlem rozeti, ilerleme ve ayarlar](screenshots/seslendirme.png)

![Mikrofon dinlenirken: yazıya dökülen metin ve zaman damgalı kayıtlar](screenshots/yaziya-dokme.png)

![Tanıma motoru bulunamadığında gösterilen uyarı](screenshots/tanima-yok.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Konuşma tanıma Türkçe yapılamaz (yukarıdaki nota bakın); metin okuma ise Türkçe sesle yapılabilir.
- Metin, seçilen sesin diliyle okunur; Türkçe metin İngilizce bir sesle okunursa telaffuz bozuk olur.
- Ses, hız ve ses düzeyi okuma sürerken değiştirilemez; okuma bitince değiştirilebilir.
- **Durdur**'a basıldığı anda söylenmekte olan cümle yazıya dökülmeyebilir.
- Serbest konuşmada tanıma doğruluğu mikrofon kalitesine ve ortam gürültüsüne bağlıdır.
- Uygulama yalnızca Windows'ta çalışır; System.Speech diğer işletim sistemlerini desteklemez.
