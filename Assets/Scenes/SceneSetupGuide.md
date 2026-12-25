# Unity Sahne Kurulum Rehberi

## Temel Sahne Yapısı

### 1. Ana Sahne Oluşturma

1. Unity'de yeni bir sahne açın (`File > New Scene`)
2. Sahneyi **MainScene** olarak kaydedin (`File > Save Scene As...`)

### 2. Kamera Ayarlaması

1. Ana kamerayı seçin (`Hierarchy > Main Camera`)
2. Inspector pane'inde aşağıdaki ayarları yapın:
   - **Projection**: Orthographic
   - **Size**: 10
   - **Position**: (0, 10, 0)
   - **Rotation**: (90, 0, 0) - Yani X ekseninde 90 derece
   - **Clear Flags**: Solid Color
   - **Background**: Açık mavi (RGB: 0.7, 0.8, 0.9)

### 3. Işıklandırmayı Ayarlama

1. Directional Light ekleyin (`GameObject > Light > Directional Light`)
2. Ayarlar:
   - **Intensity**: 1.0
   - **Color**: Beyaz (1, 1, 1)
   - **Rotation**: (50, -30, 0)

3. Ambient Light ayarlayın:
   - `Window > Rendering > Lighting > Settings`
   - **Ambient Color**: Açık gri (0.5, 0.5, 0.5)
   - **Intensity**: 0.5

### 4. Fluid Solver 2D Ekleme

1. Boş bir GameObject oluşturun (`GameObject > Create Empty`)
2. Adını **FluidSolver** olarak değiştirin
3. `FluidSolver2D` scriptini ekleyin (`Add Component > Scripts > FluidSimulation > FluidSolver2D`)
4. Ayarlar:
   - **Resolution**: 128
   - **Simulation Scale**: 10
   - **Time Step**: 0.05
   - **Solver Iterations**: 20
   - **Viscosity**: 0.0001
   - **Diffusion**: 0.0001
   - **Surface Tension**: 0.1

### 5. Paint Manager Ekleme

1. Boş bir GameObject oluşturun
2. Adını **PaintManager** olarak değiştirin
3. `PaintManager` scriptini ekleyin
4. Ayarlar:
   - Traditional Colors ve Modern Colors otomatik olarak doldurulur
   - **Brush Size**: 0.5
   - **Paint Amount**: 1.0
   - **Brush Mode**: Drip

### 6. Su Yüzeyi (Plane) Oluşturma

1. Plane ekleyin (`GameObject > 3D Object > Plane`)
2. Adını **WaterSurface** olarak değiştirin
3. Transform ayarları:
   - **Position**: (0, 0, 0)
   - **Scale**: (10, 1, 10)
4. Material ekleyin:
   - Yeni material oluşturun
   - **Shader**: Standard
   - **Color**: Su mavisi (RGB: 0.2, 0.4, 0.8)
   - **Metallic**: 0.0
   - **Smoothness**: 0.9

### 7. Kağıt Transfer Objesini Ekleme

1. Boş bir GameObject oluşturun
2. Adını **PaperTransfer** olarak değiştirin
3. `PaperTransfer` scriptini ekleyin
4. Child GameObject ekleyin:
   - Cube ekleyin (`GameObject > 3D Object > Cube`)
   - Adını **Paper** olarak değiştirin
   - **Transform**: Position (0, 5, 0), Scale (5, 0.05, 5)
   - **Material**: Beyaz kağıt materyali
     - Color: (0.95, 0.9, 0.85)
     - Shader: Standard

### 8. EbruGameManager Ekleme

1. Boş bir GameObject oluşturun
2. Adını **GameManager** olarak değiştirin
3. `EbruGameManager` scriptini ekleyin
4. References ayarlayın:
   - Fluid Solver: FluidSolver objesini sürükleyin
   - Paint Manager: PaintManager objesini sürükleyin
   - Paper Transfer: PaperTransfer objesini sürükleyin
   - Main Camera: Main Camera objesini sürükleyin

### 9. UI Kanvas Oluşturma

1. Canvas ekleyin (`GameObject > UI > Canvas`)
2. Adını **UI** olarak değiştirin
3. **Render Mode**: Screen Space - Overlay
4. **UI Scale Mode**: Scale With Screen Size
5. **Reference Resolution**: (1920, 1080)

6. EventSystem ekleyin (`GameObject > UI > Event System`)

7. UIManager ekleyin:
   - Boş bir GameObject oluşturun
   - Adını **UIManager** olarak değiştirin
   - `UIManager` scriptini ekleyin
   - References ayarlayın (GameManager, PaintManager, PaperTransfer)

### 10. UI Elemanlarını Oluşturma

#### Bath Preparation UI (Banyo Hazırlama)

1. Panel ekleyin (`GameObject > UI > Panel`)
   - Ad: **BathPreparationUI**
   - Position: (0, 0, 0)
   - Size: (400, 300)
   - Anchor: Center

2. Text ekleyin (Başlık):
   - Ad: **TitleText**
   - Text: "Banyo Hazırlama"
   - Font Size: 24
   - Position: (0, 120, 0)

3. Slider ekleyin (Su Derinliği):
   - Ad: **DepthSlider**
   - Position: (0, 60, 0)
   - Width: 300
   - Min Value: 0
   - Max Value: 1
   - Value: 0.7

4. Text ekleyin (Değer gösterimi):
   - Ad: **DepthValueText**
   - Position: (0, 30, 0)
   - Text: "70%"

5. Slider ekleyin (Kitre Oranı):
   - Ad: **KitreSlider**
   - Position: (0, 0, 0)
   - Width: 300
   - Min Value: 0
   - Max Value: 1
   - Value: 0.5

6. Text ekleyin (Değer gösterimi):
   - Ad: **KitreValueText**
   - Position: (0, -30, 0)
   - Text: "50%"

7. Button ekleyin (Başla):
   - Ad: **StartButton**
   - Position: (0, -80, 0)
   - Text: "Boyamaya Başla"
   - Size: (200, 50)

#### Painting UI (Boyama)

1. Panel ekleyin:
   - Ad: **PaintingUI**
   - Size: (800, 100)
   - Position: (0, -400, 0) (Sahnenin alt kısmı)

2. Color Selection:
   - Text: "Renk:"
   - Button: "Geleneksel" / "Modern"
   - Button: "<" (Önceki renk)
   - Text: "Kırmızı (Red)"
   - Image: Renk önizlemesi
   - Button: ">" (Sonraki renk)

3. Brush Settings:
   - Slider: Fırça Boyutu (0.1 - 5)
   - Slider: Boya Miktarı (0.1 - 5)
   - Buttons: Fırça modları (Drip, Drag, Swirl, Dropper)

4. Pattern Button:
   - Button: "Desen Oluştur"

5. Transfer Button:
   - Button: "Kağıda Aktar"

#### Transfer UI (Aktarım)

1. Panel ekleyin:
   - Ad: **TransferUI**
   - Size: (400, 200)
   - Position: (0, 0, 0)

2. Settings:
   - Slider: Temas Süresi (0.1 - 5 saniye)
   - Slider: Basınç (0.1 - 5)
   - Toggle: Otomatik Kaldırma
   - Button: "Başlat"
   - ProgressBar: Aktarım ilerlemesi

#### Drying UI (Kuruma)

1. Panel ekleyin:
   - Ad: **DryingUI**
   - Size: (300, 150)
   - Position: (0, 0, 0)

2. Elements:
   - Text: "Kuruma İşlemi..."
   - ProgressBar: Kuruma ilerlemesi
   - Button: "Kaydet"
   - Button: "Yeniden Başla"

#### Complete UI (Tamamlanmış)

1. Panel ekleyin:
   - Ad: **CompleteUI**
   - Size: (500, 400)
   - Position: (0, 0, 0)

2. Elements:
   - Image: Artwork display (Eser gösterimi)
   - Button: "Yeni Eser"
   - Button: "Çıkış"

### 11. Script References Ayarlama

UIManager scriptinde:
- bathPreparationUI: BathPreparationUI panelini atayın
- paintingUI: PaintingUI panelini atayın
- transferUI: TransferUI panelini atayın
- dryingUI: DryingUI panelini atayın
- completeUI: CompleteUI panelini atayın

Tüm slider, button ve text referanslarını ilgili UI elemanlarına atayın.

## Test Etme

1. Play moduna girin (`Ctrl + P`)
2. Banyo hazırlama ekranında:
   - Su derinliği ve kitre oranını ayarlayın
   - "Boyamaya Başla" butonuna tıklayın
3. Boyama ekranında:
   - Renk seçin
   - Fare ile su yüzeyine tıklayarak boya damlatın
   - Sağ tıklayarak sürükleyin
4. Kağıt aktarım ekranında:
   - "Başlat" butonuna tıklayın
   - Kağıdın inmesini ve çıkmasını izleyin

## Optimizasyon

1. **Çözünürlük**: Düşük performanslı cihazlar için resolution değerini 64 veya 96'ya düşürün
2. **Iterasyonlar**: solverIterations değerini 10-15'e düşürün
3. **Gölgeler**: Lighting settings'ten gölgeleri kapatın
4. **Anti-aliasing**: Quality settings'ten anti-aliasing'i kapatın

## Build Ayarları

1. `File > Build Settings`
2. Platform seçin (PC, Mac & Linux Standalone)
3. Architecture: x86_64
4. Resolution and Presentation:
   - Default Screen Width: 1280
   - Default Screen Height: 720
   - Fullscreen Mode: Windowed
5. Other Settings:
   - Scripting Backend: Mono
   - Api Compatibility Level: .NET 4.x

## Ek Notlar

- Su yüzeyi Plane objesi, FluidSolver2D scriptinin konumunu temsil eder
- Paper objesi, kağıdın fiziksel temsilidir
- UI elemanları, oyunun durumu değiştiğinde otomatik olarak gösterilir/gizlenir
- FluidSolver2D, her frame'de otomatik olarak simülasyonu günceller

## Genişletilmiş bileşenleri sahneye ekleme

1. GameManager nesnesine `EbruFeatureManager` ekleyin ve PaintManager, PaperTransfer ile EbruGameManager referanslarını atayın.
2. Aynı nesneye `EbruUXManager` ekleyin. Ses ve dil ayarları PlayerPrefs ile saklanır.
3. Mobil için ayrı bir nesneye `TouchBrushController` ekleyin; PaintManager ve ana kamera referanslarını atayın.
4. Su yüzeyi nesnesine `WaterSurface3D` ekleyin; MeshRenderer materialini atayın. Bu bileşen DOTS değildir.
5. `AkkaseController` ve `MasterReferenceMode` bileşenlerini ekleyin; PaperTransfer ve istenen referans dokusunu atayın.
6. Yeni paneller için düğmeler `SaveArtwork`, `CompleteLessonStep`, `Purchase`, `StartTimedChallenge`, `StartAkkase` ve `Compare` metotlarını çağırmalıdır.
7. Unity 2021.3 projesinde UI, TextMeshPro, Audio, Physics ve Image Conversion modüllerini Package Manager'dan etkinleştirin.
