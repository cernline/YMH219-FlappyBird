# YMH219-FlappyBird

Windows Forms ile yapılmış Flappy Bird benzeri basit bir masaüstü oyunu. Kuş Space tuşu ile yukarı zıplıyor, yer çekimi ile aşağı iniyor. Sağdan gelen engellerin arasındaki boşluktan geçmek gerekiyor. Engele veya zemine çarpınca oyun bitiyor.

YMH219 Nesne Tabanlı Programlama dersi ödevi olarak hazırlandı.

## Kullanılan Teknolojiler

- C#
- .NET 8 (Windows Forms)
- Visual Studio 2022
- NuGet paketi kullanılmadı.

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/cernline/YMH219-FlappyBird.git
   ```
2. `FlappyBird.sln` dosyasını Visual Studio ile açın.
3. F5 ile çalıştırın.

Komut satırından çalıştırmak için (.NET 8 SDK gerekli):
```
cd YMH219-FlappyBird
dotnet run --project FlappyBird
```

## Özellikler

- Space tuşu ile zıplama, Timer ile yer çekimi ve oyun döngüsü
- İki engel çifti sağdan sola kayıyor, ekrandan çıkan engel rastgele boşlukla tekrar sağdan geliyor
- Engele veya zemine çarpınca oyun duruyor ve "Oyun Bitti" yazısı çıkıyor
- Geçilen her engel için skor bir artıyor
- Yeniden Başlat butonu veya Enter tuşu ile yeni oyun
- En yüksek skor `rekor.txt` dosyasında saklanıyor

Sınıflar:

| Sınıf | Görevi |
|---|---|
| `Bird` | Kuşun hızı, yer çekimi, zıplama ve konumu |
| `Pipe` | Bir üst ve bir alt engelin hareketi, yeniden konumlanması, çarpışma kontrolü |
| `GameState` | Skor, rekor, oyunun bitip bitmediği ve engel hızı |
| `Form1` | Kontroller, Timer ve klavye olayları; diğer sınıfları kullanıyor |

## Ekran Görüntüleri

Oyun sırasında:

![Oyun](screenshots/oyun.png)

Oyun bittiğinde:

![Oyun bitti](screenshots/oyun-bitti.png)

## Bilinen Sınırlamalar

- Kuş ve engeller resim değil, renkli PictureBox kutuları.
- Skor ve rekor etiketlerinin arka planı şeffaf olduğu için engel üstlerine geldiğinde etiketin arkası gökyüzü renginde görünüyor.
- Oyun pencere açılır açılmaz başlıyor, başlamadan önce bekleme ekranı yok.
- Hız oyun boyunca sabit, seviye veya zorluk seçimi yok.
- `rekor.txt` programın çalıştığı klasöre yazılıyor; klasöre yazma izni yoksa rekor kaydedilemiyor.

## Geliştirici

Ceren Çam – 250541073
