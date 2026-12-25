# Ebru Sanatı Oyunu (Ebru Art Game)

## Genel Bakış

Bu, su yüzeyinde dijital ebru (mermerlama) sanatı yapmanızı sağlayan fizik tabanlı bir oyundur. Gerçekçi bir 2D sıvı simülasyonu kullanarak boyaların suyun üzerinde yayılmasını, karışmasını ve kağıda aktarılmasını simüle eder.

## Özellikler

### Fizik Motoru
- **2D Sıvı Simülasyonu**: Su yüzeyinin ve boyaların akışkan dinamiğine dayalı simülasyonu
- **Viskozite**: Boyaların ve suyun viskozite (akmazlık) davranışları
- **Yüzey Gerilimi**: Boyaların su yüzeyinde oluşturduğu gerilim etkileri
- **Diffüzyon**: Boyaların suyun içinde dağılım hızları
- **Kitre Desteği**: Geleneksel ebru sanatı için kitre (gum tragacanth) etkisi

### Boya Sistemleri
- **Geleneksel Renkler**: Kırmızı, mavi, sarı, yeşil, siyah, beyaz
- **Modern Renkler**: Pembe, mor, turuncu, gri
- **Fırça Modları**:
  - Damlatma (Drip): Boyayı damla damla bırakma
  - Sürükleme (Drag): Boyayı sürükleyerek yayma
  - Dairesel (Swirl): Dairesel hareketler oluşturma
  - Damlalık (Dropper): Boya damlaları bırakma

### Geleneksel Desenler
- **Battal**: Çiçek motifli geleneksel desen
- **Gelgit**: Dalga/med-cezir efekti
- **Tarama**: Tarakla yapılan desenler
- **Serpmeli**: Dalgalı çizgiler

### Kağıt Aktarım
- Sanal kağıdın su yüzeyine yerleştirilmesi
- Boyaların kağıda aktarılması
- Kağıdın kurutulması ve sonlandırılması

## Kurulum

### Gereksinimler
- Unity 2021.3 LTS veya üstü
- .NET 4.x

### Kurulum Adımları

1. **Unity Projesini Oluşturun**:
   ```
   Unity Hub'dan yeni bir 2D proje oluşturun
   ```

2. **Dosyaları Kopyalayın**:
   - `Assets/Scripts` klasöründeki tüm dosyaları Unity projenizin `Assets` klasörüne kopyalayın

3. **Sahneyi Ayarlayın**:
   - Yeni bir sahne oluşturun
   - Aşağıdaki GameObject'leri ekleyin:
     - `FluidSolver2D` (su simülasyonu)
     - `PaintManager` (boya yönetimi)
     - `PaperTransfer` (kağıt aktarım)
     - `EbruGameManager` (oyun yönetimi)
     - `UIManager` (UI kontrol)

4. **Kamera Ayarlayın**:
   - Ana kameranın Orthographic modda olduğundan emin olun
   - Size değeri 10-15 arasında olmalı

5. **UI Ayarlayın**:
   - Canvas ekleyin
   - UIManager scriptine atıfta bulunması gereken UI elementlerini oluşturun

## Kullanım

### Banyo Hazırlama
1. Su derinliğini ayarlayın (0-100%)
2. Kitre oranını ayarlayın (0-100%)
   - Kitre, boyaların suyun üzerinde kalmasını sağlar
   - Daha fazla kitre = daha kalın boya tabakası
3. "Başla" butonuna tıklayarak boya aşamasına geçin

### Boyama
1. Renk seçin (Geleneksel/Modern)
2. Fırça boyutunu ayarlayın
3. Boya miktarını ayarlayın
4. Fırça modunu seçin
5. Fare ile boya uygulayın:
   - Sol tık: Boya damlatın
   - Sağ tık + sürükle: Boya sürükleyin

### Desen Oluşturma
- "Desen Oluştur" butonuna tıklayarak geleneksel ebru desenlerini uygulayın
- 4 farklı desen arasından seçim yapın

### Kağıt Aktarım
1. Temas süresini ayarlayın (boyanın kağıda geçme süresi)
2. Basıncı ayarlayın (daha fazla basınç = daha fazla boya aktarımı)
3. Otomatik kaldırma özelliğini açıp kapatın
4. "Aktar" butonuna tıklayın
5. Kağıdın suyun yüzeyine inmesini ve çıkmasını izleyin

### Kurutma
- Kağıdın kurumasını bekleyin
- Eserinizi kaydedin veya yeni bir eser başlatın

## Teknik Detaylar

### Fizik Parametreleri

#### Su Banyosu
- **Su Derinliği**: Sıvının kalınlığını etkiler
  - Düşük derinlik = daha hızlı akış
  - Yüksek derinlik = daha yavaş akış
- **Kitre Oranı**: Yüzey gerilimini ve viskoziteyi etkiler
  - Düşük kitre = boyalar daha fazla yayılır
  - Yüksek kitre = boyalar daha az yayılır, daha net desenler

#### Boya Özellikleri
- **Yoğunluk**: Boyanın su üzerindeki kalınlığı
- **Viskozite**: Boyanın akmazlık derecesi
- **Yüzey Gerilimi**: Boyanın su üzerindeki gerilimi
- **Diffüzyon**: Boyaların karışma hızı

### Performans
- Çözünürlük: 128x128 (varsayılan)
- Zamandilimi: 0.05 saniye
- Basınç çözücü iterasyonları: 20

## Research Desk Entegrasyonu

Oyun, Research Desk'ten gelecek ebru sanatı verilerini kullanarak fizik parametrelerini ayarlayabilir:

```csharp
// Research Desk verilerini al
EbruData data = ResearchDesk.GetEbruParameters();

// Fizik parametrelerini ayarla
fluidSolver.viscosity = data.waterViscosity;
fluidSolver.surfaceTension = data.surfaceTension;
fluidSolver.diffusion = data.diffusionRate;

// Boya parametreleri
paintManager.traditionalColors[0].viscosity = data.redPaintViscosity;
paintManager.traditionalColors[0].surfaceTension = data.redPaintSurfaceTension;
```

## Dosya Yapısı

```
EbruArtGame/
├── Assets/
│   ├── Scripts/
│   │   ├── FluidSimulation/
│   │   │   └── FluidSolver2D.cs      # 2D sıvı simülasyonu
│   │   ├── Painting/
│   │   │   └── PaintManager.cs        # Boya yönetimi
│   │   ├── Tools/
│   │   │   └── PaperTransfer.cs       # Kağıt aktarım
│   │   ├── UI/
│   │   │   ├── UIManager.cs           # UI kontrol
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

## Gelecek Geliştirmeler

- [ ] 3D sıvı simülasyonu (gerçekçi dalgalar)
- [ ] Multi-touch destek (mobil cihazlar)
- [ ] VR desteği (Oculus, HTC Vive)
- [ ] Çoklu kağıt aktarım
- [ ] Boya katmanları
- [ ] Gerçek ebru sanatçıları ile işbirliği

## Lisans

Bu proje MIT Lisansı altında sunulmuştur. Dilediğiniz gibi kullanabilir, değiştirebilir ve dağıtabilirsiniz.

## Katkıda Bulunma

Katkıda bulunmak için:
1. Repository'i fork edin
2. Yeni bir branch oluşturun
3. Değişikliklerinizi commit edin
4. Pull request gönderin

## İletişim

Sorularınız veya önerileriniz için: [OpenBot Takımına mesaj gönderin]
