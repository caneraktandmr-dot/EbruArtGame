# Ebru Sanatı Oyunu (Ebru Art Game)

## Genel Bakış

Bu, su yüzeyinde dijital ebru (mermerleme) sanatı yapmanızı sağlayan fizik tabanlı bir oyundur. Gerçekçi bir 2D sıvı simülasyonu kullanarak boyaların suyun üzerinde yayılmasını, karışmasını ve kağıda aktarılmasını simüle eder.

**YENİ:** Tüm parametreler **Research Desk** araştırma raporuna göre optimize edilmiştir!

---

## ARAŞTIRMA RAPORU PARAMETRELERİ

### 📊 1. MALZEMELER VE KİMYA

- **Kitre (Gum Tragacanth):** Su viskozitesini artırır, boyaları yüzeyde tutar
- **Öd (Sığır Safrası):** Boyaların yüzeyde açılmasını sağlar, karışmasını önler
- **Boyalar:** Toprak pigmentleri, suda çözünmez, öd ile karıştırılır

### 📏 2. TEMEL FİZİK DEĞERLERİ

#### Yüzey Gerilimi
- Standart su: **~0.072 N/m**
- Kitreli su: **0.03-0.07 N/m** (kitre miktarına göre)
- Öd etkisi: Yüzey gerilimini daha da düşürür

#### Viskozite
- Saf su: **~1.0 cP**
- Kitreli su: **1.0-10.0 cP** (kitre oranı %0.5-2)
- **Boza kıvamı: Ideal değer** ⭐

#### Yoğunluk
- Su: **1000 kg/m³**
- Boyalar: **< 1000 kg/m³** (yüzebilir)

### ⚗️ 3. KİTRE PARAMETRELERİ

**Oran:** **%0.5-%2** (ağırlıkça)

| Kitre Oranı | Viskozite | Akışkanlık | Boya Yayılma Hızı | Desen Kontrolü |
|-------------|-----------|------------|-------------------|----------------|
| %0.5 (Düşük) | 1 cP | Yüksek | Hızlı | Düşük |
| %1.0 (Orta) | 5.5 cP | Orta | Orta | İyi |
| %1.5 (Yüksek) | 8 cP | Düşük | Yavaş | Yüksek |
| %2.0 (Maksimum) | 10 cP | Çok Düşük | Çok Yavaş | Mükemmel |

**Önerilen:** **%1.0 (boza kıvamı)** ⭐

### 🎨 4. ÖD PARAMETRELERİ

**Oran:** **%0.1-%0.5** (boyaya göre değişiklik gösterir)

| Renk | Öd Oranı | Karışmazlık Etkisi |
|------|----------|---------------------|
| Kırmızı | **%0.4** (0.004) | Yüksek |
| Mavi | **%0.3** (0.003) | Orta |
| Sarı | **%0.25** (0.0025) | Orta |
| Yeşil | **%0.35** (0.0035) | Yüksek |
| Siyah | **%0.45** (0.0045) | Çok Yüksek |
| Beyaz | **%0.2** (0.002) | Düşük |
| Pembe | **%0.35** (0.0035) | Yüksek |
| Mor | **%0.3** (0.003) | Orta |
| Turuncu | **%0.25** (0.0025) | Orta |
| Gri | **%0.2** (0.002) | Düşük |

**Karışmazlık Faktörü:** **0.9** (Öd sayesinde boyalar %90 oranında karışmaz)

### 🌊 5. SU DERİNLİĞİ

**Aralık:** **0.5-2.0 cm**

| Derinlik | Boya Yayılma Hızı | Desen Boyutu | Kontrol |
|----------|-------------------|--------------|---------|
| 0.5 cm (Düşük) | Hızlı | İnce desenler | Zor |
| 1.0-1.5 cm (Orta) | Orta | Dengeli | İyi ⭐ |
| 2.0 cm (Yüksek) | Yavaş | Geniş desenler | Kolay |

**Önerilen:** **1.0-1.5 cm** ⭐

### 🌡️ 6. SICAKLIK ETKİSİ

**Optimal Aralık:** **20-25°C** (oda sıcaklığı)

| Sıcaklık | Boya Yayılma Hızı | Viskozite | Diffusion Oranı |
|----------|-------------------|-----------|-----------------|
| 20°C (Düşük) | Yavaş | Yüksek | Düşük |
| 22°C (Orta) | Orta | Orta | Orta ⭐ |
| 25°C (Yüksek) | Hızlı | Düşük | Yüksek |

**Etki:** Sıcaklık arttıkça diffusion artar, viskozite azalır

### 🔬 7. DIFFÜZYON (KARIŞMA)

**Diffüzyon katsayısı:** **1e-6 - 1e-9 m²/s**

- **Öd sayesinde boyalar karışmaz** (non-mixing factor: 0.9)
- Sıcaklık arttıkça diffusion artar
- Kitre oranı arttıkça diffusion azalır

### 🎭 8. DESENLER İÇİN OPTİMİZE PARAMETRELER

#### Battal Ebru ⭐
- **Viskozite:** Yüksek (**5-10 cP**)
- **Diffusion:** Düşük (**0.001**)
- **Surface tension:** **0.05 N/m**
- **Ayarlar:** %2 kitre, %0.4 öd, 1.5 cm derinlik, 22°C
- **Açıklama:** Geleneksel çiçek deseni, net hatlar

#### Gelgit Ebru ⭐
- **Viskozite:** Orta (**3-5 cP**)
- **Surface tension:** **0.04 N/m**
- **Çizgi kalınlığı:** **1-3 mm**
- **Ayarlar:** %1 kitre, %0.3 öd, 1.0 cm derinlik, 23°C
- **Açıklama:** Dalga/med-cezir efekti, akıcı desenler

#### Taraklı Ebru ⭐
- **Viskozite:** Orta-Yüksek (**4-8 cP**)
- **Surface tension:** **0.04-0.06 N/m**
- **Tarak aralığı:** **2-5 mm**
- **Ayarlar:** %1.5 kitre, %0.35 öd, 1.2 cm derinlik, 22°C
- **Açıklama:** Tarakla yapılan desenler, düzenli çizgiler

#### Çiçek Ebru ⭐
- **Viskozite:** Düşük-Orta (**1-3 cP**)
- **Diffusion:** Çok düşük (**0.0005**)
- **Ayarlar:** %0.75 kitre, %0.25 öd, 0.8 cm derinlik, 21°C
- **Açıklama:** Hassas kontrol gerektiren çiçek desenleri

### ⚙️ 9. FLUID SOLVER AYARLARI

| Parametre | Değer | Açıklama |
|-----------|-------|-----------|
| Time step | **0.01-0.1s** | Simülasyon zaman adımı |
| Grid resolution | **128x128** | Çözünürlük (denge noktası) ⭐ |
| Viscosity coefficient | **0.01-0.1** | Viskozite katsayısı |
| Surface tension coefficient | **0.01-0.1** | Yüzey gerilim katsayısı |
| Density difference | **0.1-0.5** | Boya/su yoğunluk farkı |
| Diffusion rate | **0.001-0.1** | Diffüzyon oranı |
| Solver iterations | **20** | Basınç çözücü iterasyon sayısı |

---

## Özellikler

### 🎯 Fizik Motoru
- **2D Sıvı Simülasyonu:** Su yüzeyinin ve boyaların akışkan dinamiğine dayalı simülasyonu (Stable Fluids method)
- **Viskozite:** Boyaların ve suyun viskozite (akmazlık) davranışları
- **Yüzey Gerilimi:** Boyaların su yüzeyinde oluşturduğu gerilim etkileri
- **Diffüzyon:** Boyaların suyun içinde dağılım hızları
- **Kitre Desteği:** Geleneksel ebru sanatı için kitre (gum tragacanth) etkisi
- **Öd Desteği:** Boyaların karışmasını önleyen öd (sığır safrası) etkisi
- **Sıcaklık Etkisi:** Sıcaklığa göre viskozite ve diffusion ayarlaması

### 🎨 Boya Sistemleri
- **11 Geleneksel ve Modern Renk:**
  - Geleneksel: Kırmızı, Mavi, Sarı, Yeşil, Siyah, Beyaz
  - Modern: Pembe, Mor, Turuncu, Gri
- **Her renk için özel öd gereksinimi** (Research Desk verilerine göre)

### 🖌️ Fırça Modları
- **Damlatma (Drip):** Boyayı damla damla bırakma
- **Sürükleme (Drag):** Boyayı sürükleyerek yayma
- **Dairesel (Swirl):** Dairesel hareketler oluşturma
- **Damlalık (Dropper):** Boya damlaları bırakma

### 🎨 Geleneksel Desenler
- **Battal:** Çiçek motifli geleneksel desen
- **Gelgit:** Dalga/med-cezir efekti
- **Tarama:** Tarakla yapılan desenler
- **Serpmeli:** Dalgalı çizgiler

### 🎭 Desen Ön Ayarları
Oyun artık **4 farklı desene özel ön ayarlar** sunuyor:
- Her desen için optimize edilmiş kitre, öd, su derinliği ve sıcaklık ayarları
- Tek tıkla istediğiniz desene uygun ayarları uygulayabilirsiniz

### 📜 Kağıt Aktarım
- Sanal kağıdın su yüzeyine yerleştirilmesi
- Boyaların kağıda aktarılması
- Kağıdın kurutulması ve sonlandırılması

---

## Kurulum

### Gereksinimler
- Unity 2021.3 LTS veya üstü
- .NET 4.x

### Kurulum Adımları

1. **Unity Projesini Oluşturun:**
   ```
   Unity Hub'dan yeni bir 2D proje oluşturun
   ```

2. **Dosyaları Kopyalayın:**
   - `Assets/Scripts` klasöründeki tüm dosyaları Unity projenizin `Assets` klasörüne kopyalayın

3. **Sahneyi Ayarlayın:**
   - Yeni bir sahne oluşturun
   - Aşağıdaki GameObject'leri ekleyin:
     - `FluidSolver2D` (su simülasyonu)
     - `PaintManager` (boya yönetimi)
     - `PaperTransfer` (kağıt aktarım)
     - `EbruGameManager` (oyun yönetimi)
     - `UIManager` (UI kontrol)

4. **Kamera Ayarlayın:**
   - Ana kameranın Orthographic modda olduğundan emin olun
   - Size değeri 10-15 arasında olmalı

5. **UI Ayarlayın:**
   - Canvas ekleyin
   - UIManager scriptine atıfta bulunması gereken UI elementlerini oluşturun

---

## Kullanım Kılavuzu

### 🧪 Banyo Hazırlama

1. **Su Derinliğini Ayarlayın:**
   - **Aralık:** 0.5-2.0 cm
   - **Önerilen:** 1.0 cm (boza kıvamı için ideal)
   - **Etki:** Düşük derinlik = hızlı akış, Yüksek derinlik = yavaş akış

2. **Kitre Oranını Ayarlayın:**
   - **Aralık:** %0.5-%2 (0.005-0.02)
   - **Önerilen:** %1.0
   - **Etki:** Daha fazla kitre = daha kalın boya tabakası, daha net desenler

3. **Öd Oranını Ayarlayın:**
   - **Aralık:** %0.1-%0.5 (0.001-0.005)
   - **Önerilen:** %0.3
   - **Etki:** Daha fazla öd = boyalar daha az karışır

4. **Sıcaklığı Ayarlayın:**
   - **Aralık:** 20-25°C
   - **Önerilen:** 22°C
   - **Etki:** Yüksek sıcaklık = boyalar daha hızlı yayılır

5. **Ön Ayar Kullanın:**
   - **Battal:** Yüksek viskozite, düşük diffusion
   - **Gelgit:** Orta viskozite, orta yüzey gerilimi
   - **Taraklı:** Orta-Yüksek viskozite
   - **Çiçek:** Düşük-Orta viskozite, çok düşük diffusion

6. **"Başla" butonuna tıklayarak boya aşamasına geçin**

### 🎨 Boyama

1. **Renk Seçin:**
   - **Geleneksel Renkler:** Kırmızı, Mavi, Sarı, Yeşil, Siyah, Beyaz
   - **Modern Renkler:** Pembe, Mor, Turuncu, Gri
   - **Her renk için öd gereksinimi otomatik olarak ayarlanır!**

2. **Fırça Boyutunu Ayarlayın:**
   - **Aralık:** 0.1-5.0
   - **Önerilen:** 0.5-1.0

3. **Boya Miktarını Ayarlayın:**
   - **Aralık:** 0.1-5.0
   - **Önerilen:** 1.0

4. **Fırça Modunu Seçin:**
   - **Drip:** Boya damlatın
   - **Drag:** Boya sürükleyin
   - **Swirl:** Dairesel hareketler oluşturun
   - **Dropper:** Boya damlaları bırakın

5. **Fare ile Boya Uygulayın:**
   - **Sol tık:** Boya damlatın
   - **Sağ tık + sürükle:** Boya sürükleyin

### 🎭 Desen Oluşturma

**Yöntem 1: Manuel Boyama**
- Seçtiğiniz renk ve fırça moduyla serbestçe boya uygulayın
- Farklı renkleri karıştırarak kendi desenlerinizi oluşturun

**Yöntem 2: Ön Tanımlı Desenler**
- "Desen Oluştur" butonuna tıklayın
- 4 farklı geleneksel ebru deseni arasından seçim yapın:
  - **Battal:** Çiçek motifli desen
  - **Gelgit:** Dalga efekti
  - **Tarama:** Tarakla yapılan desen
  - **Serpmeli:** Dalgalı çizgiler

**Yöntem 3: Desen Ön Ayarları**
- İstediğiniz desene uygun ayarları tek tıkla uygulayın
- Önceden ayarlanmış kitre, öd, su derinliği ve sıcaklık değerleri

### 📜 Kağıt Aktarım

1. **Temas Süresini Ayarlayın:**
   - **Aralık:** 0.1-5.0 saniye
   - **Önerilen:** 1.0 saniye
   - **Etki:** Daha uzun süre = daha fazla boya aktarımı

2. **Basıncı Ayarlayın:**
   - **Aralık:** 0.1-2.0
   - **Önerilen:** 1.0
   - **Etki:** Daha fazla basınç = daha fazla boya aktarımı

3. **Otomatik Kaldırma Özelliğini Açın/Kapatın:**
   - **Açık:** Kağıt otomatik olarak kaldırılır
   - **Kapalı:** Manuel olarak kaldırmanız gerekir

4. **"Aktar" butonuna tıklayın**
5. **Kağıdın suyun yüzeyine inmesini ve çıkmasını izleyin**

### 🌞 Kurutma

- Kağıdın kurumasını bekleyin
- Kuruma işlemi tamamlandığında eseriniz hazır olacaktır

### 💾 Eseri Kaydetme

1. **"Kaydet" butonuna tıklayın**
2. Eseriniz otomatik olarak kaydedilecektir
3. **"Yeni Eser" butonuna tıklayarak yeni bir eser başlatabilirsiniz**

---

## Teknik Detaylar

### Fizik Parametreleri

#### Su Banyosu
- **Su Derinliği:** Sıvının kalınlığını etkiler
  - Düşük derinlik = daha hızlı akış
  - Yüksek derinlik = daha yavaş akış
- **Kitre Oranı:** Yüzey gerilimini ve viskoziteyi etkiler
  - Düşük kitre = boyalar daha fazla yayılır
  - Yüksek kitre = boyalar daha az yayılır, daha net desenler

#### Öd (Sığır Safrası)
- **Karışmazlık Faktörü:** 0.9 (boyalar %90 oranında karışmaz)
- **Yüzey Gerilim Etkisi:** Öd, yüzey gerilimini düşürerek boyaların yayılmasını kolaylaştırır

#### Boya Özellikleri
- **Yoğunluk:** Boyanın su üzerindeki kalınlığı (1.05-1.25)
- **Viskozite:** Boyanın akmazlık derecesi (0.0007-0.0018 Pa.s)
- **Yüzey Gerilimi:** Boyanın su üzerindeki gerilimi (0.04-0.07 N/m)
- **Diffüzyon:** Boyaların karışma hızı (0.00008-0.0002 m²/s)

### Performans Ayarları

| Parametre | Değer | Açıklama |
|-----------|-------|-----------|
| Çözünürlük | 128x128 | Varsayılan, dengeli performans/kalite |
| Zaman Adımı | 0.05s | Varsayılan, stabil simülasyon |
| Basınç Iterasyonları | 20 | Varsayılan, yeterli doğruluk |

**Performans İpuçları:**
- Düşük çözünürlük (64x64): Mobil cihazlar için
- Yüksek çözünürlük (256x256): PC için, daha detaylı desenler
- Düşük zaman adımı (0.01s): Daha yumuşak simülasyon
- Yüksek zaman adımı (0.1s): Daha hızlı simülasyon

### Kitre Viskozite Dönüşüm Formülü

```
Kitre Oranı (%) = kitreRatio * 100
Normalize Edilmiş = (Kitre Oranı - 0.5) / (2.0 - 0.5)
Viskozite (cP) = 1 + Normalize Edilmiş * 9
Viskozite (Pa.s) = Viskozite (cP) * 0.001
```

**Örnek:**
- %0.5 kitre → 1 cP = 0.001 Pa.s
- %1.0 kitre → 5.5 cP = 0.0055 Pa.s
- %2.0 kitre → 10 cP = 0.01 Pa.s

### Öd Yüzey Gerilim Formülü

```
Kitre Yüzey Mod = 0.07 - (0.04 * Normalize Edilmiş Kitre)
Öd Yüzey Mod = 0.02 * (bileRatio / 0.005)
Yüzey Gerilimi = 0.072 - Kitre Yüzey Mod - Öd Yüzey Mod
```

### Sıcaklık Diffusion Formülü

```
Sıcaklık Normalize = (Sıcaklık - 20) / (25 - 20)
Sıcaklık Diffusion = 0.001 + Sıcaklık Normalize * 0.009
Kitre Diffusion Faktörü = 1.0 - (Normalize Edilmiş Kitre * 0.5)
Diffüzyon Oranı = Sıcaklık Diffusion * Kitre Diffusion Faktörü
```

---

## Research Desk Entegrasyonu

Oyun, **Research Desk**'ten gelecek ebru sanatı verilerini kullanarak fizik parametrelerini otomatik olarak ayarlayabilir:

```csharp
// Research Desk verilerini al
EbruData data = EbruDataLoader.GetData();

// Fizik parametrelerini ayarla
fluidSolver.SetKitreRatio(data.kitreRatio);
fluidSolver.SetBileRatio(data.bileRatio);
fluidSolver.SetWaterDepth(data.waterDepth);
fluidSolver.SetTemperature(data.temperature);

// Boya parametreleri
paintManager.traditionalColors = EbruDataLoader.ConvertToPaintManagerColors();
paintManager.modernColors = EbruDataLoader.ConvertToModernPaintManagerColors();

// Desen ön ayarları
EbruDataLoader.ApplyPatternPreset(EbruData.PatternType.Battal, fluidSolver, paintManager);
```

### Veri Kaynağı

Tüm parametreler **ebru_arastirma_raporu.md** dosyasından alınmıştır:
- 11 farklı renk için öd gereksinimleri
- 4 farklı desen için optimize edilmiş ayarlar
- Temel fizik sabitleri (viskozite, yüzey gerilimi, diffüzyon)
- Kitre ve öd etkileri

---

## Dosya Yapısı

```
EbruArtGame/
├── Assets/
│   ├── Scripts/
│   │   ├── Data/
│   │   │   ├── EbruData.cs          # Tüm araştırma parametreleri ve ön ayarlar
│   │   │   └── ResearchDeskIntegration.cs
│   │   ├── FluidSimulation/
│   │   │   └── FluidSolver2D.cs      # 2D sıvı simülasyonu (Stable Fluids + Ebru fizik)
│   │   ├── Painting/
│   │   │   └── PaintManager.cs        # Boya yönetimi (11 renk, öd gereksinimleri)
│   │   ├── Tools/
│   │   │   └── PaperTransfer.cs       # Kağıt aktarım
│   │   ├── UI/
│   │   │   ├── UIManager.cs           # UI kontrol (kitre, öd, su derinliği, sıcaklık)
│   │   │   └── ProgressBar.cs         # İlerleme çubuğu
│   │   └── EbruGameManager.cs         # Oyun yönetimi
│   ├── Prefabs/
│   ├── Sprites/
│   ├── Scenes/
│   │   └── MainScene.unity
│   └── Materials/
├── ProjectSettings/
└── README.md
```

---

## Sorun Giderme

### Sık Sorulan Sorunlar

**Soru:** Boyalar karışıyor, net desenler oluşturamıyorum
- **Çözüm 1:** Öd oranını artırın (%0.3-0.5)
- **Çözüm 2:** Kitre oranını artırın (%1.5-2.0)
- **Çözüm 3:** Battal ön ayarını uygulayın

**Soru:** Boyalar çok hızlı yayılıyor
- **Çözüm 1:** Kitre oranını artırın (%1.5-2.0)
- **Çözüm 2:** Su derinliğini azaltın (0.5-1.0 cm)
- **Çözüm 3:** Sıcaklığı düşürün (20-22°C)

**Soru:** Boyalar hiç yayılmıyor
- **Çözüm 1:** Kitre oranını azaltın (%0.5-1.0)
- **Çözüm 2:** Öd oranını azaltın (%0.1-0.2)
- **Çözüm 3:** Su derinliğini artırın (1.5-2.0 cm)
- **Çözüm 4:** Sıcaklığı yükseltin (23-25°C)

**Soru:** Desenler pürüzlü görünüyor
- **Çözüm 1:** Çözünürlüğü artırın (256x256)
- **Çözüm 2:** Zaman adımını küçültün (0.01s)
- **Çözüm 3:** Basınç iterasyonlarını artırın (40-50)

---

## Genişletilmiş özellik katmanı

`Assets/Scripts/Features` altındaki bileşenler şu işlevleri sağlar:

- **EbruFeatureManager:** Eser kaydı (1024x1024 ve 2048x2048 PNG), yeniden adlandırma, favoriler, silme ve yerel dosya paylaşım bağlantısı; dört dersin ilerlemesi; puan, seviye ve 20 başarım; sanal para ve dükkan; 60/120/180 saniyelik meydan okuma; deterministik desen önerileri.
- **EbruUXManager:** Yerel olarak üretilen ses efektleri/müzik, koyu/açık/renkli tema ve İngilizce, Türkçe, Arapça, Farsça, Fransızca, İtalyanca, Çince, Japonca metin desteği.
- **TouchBrushController:** Tek dokunma ile boyama, iki parmakla yakınlaştırma ve döndürme.
- **WaterSurface3D:** Animasyonlu 3D su mesh'i ve normal hesaplama. Bu, DOTS/ECS sıvı çözücü değildir.
- **AkkaseController:** Mevcut kağıt transferinden 2–4 baskı simülasyonu. Arap zamkı burada aktarım gücü ayarıdır, kimya simülasyonu değildir.
- **MasterReferenceMode:** Kullanıcı veya üretilmiş referans görseli ile piksel tabanlı benzerlik ölçümü.

Bu katman veri ve oyun mantığını sağlar; yeni galeri/ders/dükkan panellerinin düğmelerini sahne UI'sına bağlamak gerekir. Gerçek sanatçı görseli kütüphanesi, çevrimiçi paylaşım, DOTS/ECS, Oculus VR/AR ve haptik, ML-Agents tabanlı yapay zekâ ve Android/iOS build dosyaları bu değişiklikle tamamlanmamıştır; ilgili SDK, görsel varlıkları, cihaz ve build onayı gerekir.

EditMode testleri `Assets/Tests/Editor/EbruFeatureTests.cs` altındadır.

---

## Gelecek Geliştirmeler

- [ ] 3D sıvı simülasyonu (gerçekçi dalgalar)
- [ ] Multi-touch destek (mobil cihazlar)
- [ ] VR desteği (Oculus, HTC Vive)
- [ ] Çoklu kağıt aktarım
- [ ] Boya katmanları
- [ ] Gerçek ebru sanatçıları ile işbirliği
- [ ] AI destekli desen önerileri
- [ ] Online galeriler ve paylaşım

---

## Lisans

Bu proje **MIT Lisansı** altında sunulmuştur. Dilediğiniz gibi kullanabilir, değiştirebilir ve dağıtabilirsiniz.

```
MIT License

Copyright (c) 2024 EbruArtGame

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

---

## Katkıda Bulunma

Katkıda bulunmak için:

1. Repository'i fork edin
2. Yeni bir branch oluşturun (`git checkout -b feature/AmazingFeature`)
3. Değişikliklerinizi commit edin (`git commit -m 'Add AmazingFeature'`)
4. Push edin (`git push origin feature/AmazingFeature`)
5. Pull request gönderin

---

## İletişim

Sorularınız veya önerileriniz için:

- **OpenBot Takımı**
- **Research Desk**
- **Ebru Sanatı Topluluğu**

---

## Teşekkürler

- **Norbert Bodziony** ve OpenBot ekibine
- **Research Desk** araştırma raporuna
- **Geleneksel Ebru Sanatçıları**na
- **Unity Community**

---

**© 2024 EbruArtGame - Tüm hakları saklıdır**

*Research Desk verileriyle hazırlanmıştır.* ⭐
