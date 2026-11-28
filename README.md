# Flappy Bird (YMH219-FlappyBird)

Windows Forms ile geliştirilmiş, Flappy Bird benzeri basit bir masaüstü oyunu.
Kuş klavye ile zıplatılır, yer çekimiyle düşer; borulara veya zemine çarpmadan
ilerledikçe skor artar.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

## Kullanılan Teknolojiler
- C# / .NET 9
- Windows Forms (Timer, KeyDown, Paint olayları)
- System.Drawing (GDI+) ile çizim
- Ek NuGet paketi kullanılmamıştır

## Kurulum ve Çalıştırma
1. Visual Studio 2022 veya üzerini ".NET masaüstü geliştirme" iş yüküyle kurun.
2. Depoyu klonlayın:
   `git clone https://github.com/Mehmetsait21/YMH219-FlappyBird.git`
3. `FlappyBird/FlappyBird.sln` dosyasını Visual Studio ile açın.
4. F5 ile çalıştırın.

## Nasıl Oynanır
| Tuş | İşlev |
|---|---|
| BOŞLUK / Fare tıklaması | Zıpla (ilk basış oyunu başlatır) |
| P | Duraklat / Devam et |
| F2 | Yeni oyun |
| ENTER | Oyun bitince yeniden başla |

## Özellikler
- Timer ile oyun döngüsü (yaklaşık 50 kare/saniye)
- Yer çekimi ve zıplama fiziği
- Sağdan sola hareket eden 3 boru; ekrandan çıkan boru rastgele yükseklikle yeniden konumlandırılır
- Boru ve zemin çarpışma kontrolü, Game Over ekranı
- Geçilen her boru için skor artışı
- Her 5 puanda oyun hızının artması
- En yüksek skorun dosyada saklanması (`%AppData%\FlappyBird\enyuksekskor.txt`)
- Menüden Yeni Oyun, Duraklat ve yardım

## Ekran Görüntüleri

### Başlangıç Ekranı
![Başlangıç ekranı](screenshots/1.png)

### Oyun Sırasında
![Oyun sırasında](screenshots/2.png)

### Game Over
![Game Over ekranı](screenshots/3.png)

## Proje Yapısı
- `Kus.cs` — Oyuncu (konum, dikey hız, zıplama, yer çekimi)
- `Boru.cs` — Engel (üst-alt boru çifti, kaydırma, yeniden konumlandırma)
- `Oyun.cs` — Oyun durumu (skor, hız, çarpışma, en yüksek skor kaydı)
- `Form1.cs` — Timer, klavye olayları ve çizim

## Bilinen Sınırlamalar / Geliştirme Notları
- Çarpışma kontrolü dikdörtgen sınırlarla yapılır; kuşun köşeleri bazen erken çarpmış sayılabilir.
- Ses efekti ve zorluk seviyesi seçimi yoktur.
- Pencere boyutu sabittir.

## Geliştiren
- Ad Soyad: Mehmet Sait TAYŞİ
- Öğrenci No: 250541074
