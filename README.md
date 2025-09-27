# C# Windows Forms ile Flappy Bird Oyunu

Bu proje, Visual Studio 2022 kullanılarak C# dili ve Windows Forms platformunda geliştirilmiş klasik bir Flappy Bird oyunudur. Proje, bir ödev kapsamında temel oyun mekaniklerini, çarpışma tespitini ve oyun durumu yönetimini içerecek şekilde sıfırdan oluşturulmuştur.

## Ekran Görüntüleri

Oyunun farklı anlarından alınmış ekran görüntüleri aşağıdadır.

**Oyun İçi Görüntü**
*Buraya oyunun akıcı bir anının ekran görüntüsünü ekleyebilirsiniz.*
![Oynanış Ekran Görüntüsü](https://i.imgur.com/example.png)

**Oyun Bitti Ekranı**
*Buraya kuşun bir engele çarptığı ve "Oyun Bitti" mesajının göründüğü anın ekran görüntüsünü ekleyebilirsiniz.*
![Oyun Bitti Ekran Görüntüsü](https://i.imgur.com/example2.png)

**Not:** Yukarıdaki `https://i.imgur.com/...` linklerini kendi ekran görüntüsü linklerinizle değiştirmeyi unutmayın.

## Kullanılan Teknolojiler

*   **Dil:** C#
*   **Platform:** .NET Framework
*   **Arayüz:** Windows Forms (WinForms)
*   **Geliştirme Ortamı:** Visual Studio 2022

## Oyunun Özellikleri

*   **Oyuncu Kontrolü:** **Boşluk (Space)** tuşuna basıldığında kuş yukarı doğru zıplar.
*   **Dinamik Engeller:** Borular sağdan sola doğru sürekli hareket ederek oyuncuya meydan okur.
*   **Skor Sistemi:** Oyuncu, her bir boru setini başarıyla geçtiğinde skoru 1 puan artar.
*   **Çarpışma Tespiti:** Kuşun borulara, tavana veya formun en alt kenarına çarpması durumunda oyun sona erer.
*   **Yeniden Başlatma:** Oyun bittiğinde, ekranda beliren mesajla oyuncuya **'R'** tuşuna basarak oyunu yeniden başlatma seçeneği sunulur.

## Geliştirme Süreci

Oyunun geliştirilmesi aşağıdaki mantıksal adımlarla gerçekleştirilmiştir:

1.  **Proje Kurulumu:** Visual Studio 2022 üzerinde bir Windows Forms App (.NET Framework) projesi oluşturuldu.
2.  **Arayüz Tasarımı:**
    *   Oyuncu (kuş) ve borular (alt/üst) için `PictureBox` nesneleri forma eklendi.
    *   Oyunun arka planı, doğrudan Form'un `BackgroundImage` özelliği kullanılarak ayarlandı.
    *   Skoru göstermek için bir `Label` nesnesi eklendi ve `AutoSize` özelliği `True` yapılarak metnin sığması garantilendi.
    *   Oyun döngüsünü sağlamak için bir `Timer` bileşeni eklendi.
3.  **Oyun Mantığı ve Fizik:**
    *   `Timer` bileşeninin `Tick` olayı, oyunun ana döngüsü olarak kullanıldı.
    *   Her "tick" anında yerçekimi simüle edilerek kuşun aşağı düşmesi ve boruların sola doğru sabit hızda kayması sağlandı.
4.  **Kontroller ve Kullanıcı Etkileşimi:**
    *   Formun `KeyDown` ve `KeyUp` olayları kullanılarak **Boşluk** tuşu dinlendi. `KeyDown` anında yerçekimi negatife çevrilerek zıplama, `KeyUp` anında ise normale döndürülerek düşüş sağlandı.
5.  **Oyun Durumu Yönetimi:**
    *   Oyunun bitip bitmediğini takip etmek için `isGameOver` adında bir `bool` değişkeni kullanıldı.
    *   `endGame()` metodu ile oyun durduruldu, "Oyun Bitti" mesajı gösterildi ve `isGameOver` durumu `true` yapıldı.
    *   `restartGame()` metodu ile tüm değişkenler (skor, kuş pozisyonu, boru pozisyonları) sıfırlandı ve oyun başlangıç durumuna getirildi.
    *   `KeyDown` olayı, `isGameOver` durumuna göre ya zıplama (oyun devam ederken) ya da yeniden başlatma (oyun bittiğinde) komutunu çalıştıracak şekilde düzenlendi.

## Kurulum ve Çalıştırma

### Geliştiriciler İçin

1.  Bu depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin.
2.  `FlappyBirdOdev.sln` dosyasını Visual Studio 2022 veya üzeri bir sürüm ile açın.
3.  Projeyi derlemek ve çalıştırmak için **F5** tuşuna basın veya üst menüdeki **Başlat** butonuna tıklayın.

### Kullanıcılar İçin

Projenin derlenmiş ve çalıştırılabilir `.exe` versiyonu için **Yayınlama (Publish)** klasöründeki dosyalara göz atabilirsiniz.

---
**Bu ödev Ali Emir Kürklü tarafından hazırlanmıştır.**
