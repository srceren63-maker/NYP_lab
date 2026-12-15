# Akıllı Ev Cihaz Yönetim Sistemi

## Proje Açıklaması

Bu proje, C# programlama dili kullanılarak geliştirilen konsol tabanlı bir akıllı ev cihaz yönetim sistemidir. Projede lambalar, klimalar ve güvenlik sistemleri ortak bir cihaz yapısı üzerinden yönetilmektedir.

Projenin amacı; nesne yönelimli programlama (OOP) prensiplerini kullanarak cihaz ekleme, listeleme, açma, kapatma ve cihaz türlerine özel ayarlama işlemlerini gerçekleştirmektir.

## Proje Gereksinimleri

### 1. Mevcut Özelliklerin Korunması

Birinci haftadaki projeden devam edilmelidir. Aşağıdaki özellikler çalışmaya devam etmelidir:

- Cihaz listeleme
- Cihaz ekleme
- Cihaz açma
- Cihaz kapatma

### 2. Soyut Cihaz Sınıfı

Birinci haftada kullanılan `Cihaz` sınıfı, bütün cihazların ortak özelliklerini taşıyan soyut (`abstract`) bir sınıfa dönüştürülmelidir.

Bu sınıfta aşağıdaki bilgiler tutulmalıdır:

- `Kimlik`
- `Ad`
- `AcikMi`

### 3. Cihaz Sınıflarının Oluşturulması

Aşağıdaki sınıflar oluşturulmalı ve `Cihaz` sınıfından türetilmelidir:

- `Lamba`
- `Klima`
- `GuvenlikSistemi`

### 4. Başlangıç Durumu

Yeni oluşturulan bütün cihazlar, birinci haftadaki projede olduğu gibi kapalı durumda başlamalıdır.

### 5. Lamba Özellikleri

Lambaya `Parlaklik` özelliği eklenmelidir.

- Başlangıç değeri 50 olmalıdır.
- Yalnızca 1-100 arasındaki değerler kabul edilmelidir.

### 6. Klima Özellikleri

Klimaya `HedefSicaklik` özelliği eklenmelidir.

- Başlangıç değeri 24 °C olmalıdır.
- Yalnızca 16-30 °C arasındaki değerler kabul edilmelidir.

### 7. Ayarlanabilir Cihaz Arayüzü

Lamba ve klimanın ortak olarak ayarlanabilir cihazlar olduğunu ifade etmek için `IAyarlanabilir` adında bir interface oluşturulmalıdır.

Güvenlik sistemi bu interface'i kullanmamalıdır.

### 8. Cihaz Ayarlama Menüsü

Birinci haftadaki menüye **Cihaz Ayarla** seçeneği eklenmelidir.

### 9. Cihaz Ayarlama İşlemi

Cihaz ayarlama işleminde aşağıdaki kurallar uygulanmalıdır:

- Kullanıcıdan cihaz kimliği alınmalıdır.
- Cihaz bulunamazsa kullanıcı bilgilendirilmelidir.
- Kapalı durumdaki bir lamba veya klima ayarlanmamalıdır.
- Lamba seçildiğinde parlaklık değeri değiştirilmelidir.
- Klima seçildiğinde hedef sıcaklık değiştirilmelidir.
- Güvenlik sistemi seçildiğinde cihazın ayarlanabilir olmadığı belirtilmelidir.

### 10. Geçersiz Değer Kontrolü

Geçersiz bir parlaklık veya sıcaklık değeri girildiğinde mevcut değer değiştirilmemelidir.

### 11. Cihazların Listelenmesi

Cihazlar listelenirken cihaz türüne özel bilgiler de gösterilmelidir:

- **Lamba:** Parlaklık değeri
- **Klima:** Hedef sıcaklık değeri
- **Güvenlik Sistemi:** Açık/kapalı durumu

## Kullanılan OOP Prensipleri

- **Encapsulation (Kapsülleme):** Cihaz özelliklerinin kontrollü şekilde değiştirilmesi.
- **Inheritance (Kalıtım):** Lamba, Klima ve GuvenlikSistemi sınıflarının Cihaz sınıfından türetilmesi.
- **Abstraction (Soyutlama):** Ortak cihaz özelliklerinin abstract sınıfta toplanması.
- **Polymorphism (Çok Biçimlilik):** Farklı cihazların ortak metotlar üzerinden yönetilmesi.
- **Interface:** Ayarlanabilir cihazların ortak davranışının `IAyarlanabilir` arayüzüyle tanımlanması.

## Projenin Amacı

Bu proje ile C# dilinde sınıflar, nesneler, kalıtım, soyutlama, kapsülleme, çok biçimlilik ve interface kullanımı gibi temel nesne yönelimli programlama kavramlarının uygulanması amaçlanmaktadır.

---

## 3. Hafta Güncellemesi

### Yapılan Geliştirmeler

Bu haftada Akıllı Ev Simülatörü projesine bildirim sistemi eklendi ve cihaz yönetimi `Program` sınıfından ayrılarak `CihazYoneticisi` sınıfına taşındı.

Eklenen yapılar:
- **IBildirimServisi:** Bildirim gönderme davranışını tanımlayan interface.
- **KonsolBildirimServisi:** Bildirimleri konsola yazdıran sınıf.
- **CihazYoneticisi:** Cihaz ekleme, bulma, listeleme, açma, kapatma ve ayarlama işlemlerini yöneten sınıf.

### Sorular ve Cevaplar

1. **CihazYoneticisi neden oluşturuldu?**

   Cihaz yönetimi işlemlerini `Program` sınıfından ayırmak ve her sınıfın tek bir sorumluluğa sahip olmasını sağlamak için oluşturulmuştur. Böylece kodun okunabilirliği, düzenlenebilirliği ve sürdürülebilirliği artırılmıştır.

2. **CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?**

   Çünkü sistemin belirli bir bildirim yöntemine bağımlı olmasını istemiyoruz. `IBildirimServisi` interface'i kullanılarak gevşek bağlılık sağlanmıştır. Böylece konsol bildirimi yerine SMS veya başka bir bildirim servisi kullanılabilir.

3. **Bildirim servisi neden constructor üzerinden verilmektedir?**

   Dependency Injection prensibini uygulamak için bildirim servisi constructor üzerinden dışarıdan verilmektedir. Böylece `CihazYoneticisi` bildirim servisinin oluşturulmasından sorumlu olmaz ve farklı bildirim servisleri kolayca kullanılabilir.

4. **Kullanılan SOLID prensipleri nelerdir?**

   - **SRP (Single Responsibility Principle – Tek Sorumluluk Prensibi):** `CihazYoneticisi` cihaz yönetiminden, `KonsolBildirimServisi` ise bildirim göndermekten sorumludur.
   - **OCP (Open/Closed Principle – Açık/Kapalı Prensibi):** Yeni bildirim servisleri eklenebilir. Mevcut `CihazYoneticisi` sınıfında değişiklik yapılması gerekmez.
   - **DIP (Dependency Inversion Principle – Bağımlılıkların Tersine Çevrilmesi Prensibi):** `CihazYoneticisi` somut `KonsolBildirimServisine` değil, `IBildirimServisi` interface'ine bağımlıdır.

---

## 4. Hafta Güncellemesi (Final Sürümü)

### Yapılan Geliştirmeler

Bu haftada projeye dosya tabanlı işlem geçmişi kaydı/okuma desteği, senaryo çalıştırma özelliği ve genişletilmiş hata/doğrulama kontrolleri eklendi.

Eklenen ve güncellenen yapılar:
- **DosyaKayitServisi:** Yeni kayıtları mevcut dosyanın sonuna ekleyen (`Append`), program yeniden başlatıldığında önceki kayıtları silmeyen ve işlem geçmişini okuyan sınıf.
- **Senaryo Desteği (`Evden Çıkış`):** Lambaları ve klimaları kapatıp güvenlik sistemini açan senaryo akışı eklendi.
- **Kapalı Cihazı Ayarlama Kontrolü:** Kapalı durumdaki cihazlarda ayar yapılmaya çalışıldığında hata döndürülür.
- **Güncellenmiş Menü (`1–7` ve `0`):** `Cihazlari Listele`, `Cihaz Ekle`, `Cihaz Ac`, `Cihaz Kapat`, `Cihaz Ayarla`, `Senaryo Calistir`, `Islem Gecmisini Goster` ve `Cikis` seçenekleri tanımlandı.

### Gereksinimler ve Hata Durumları

- Yeni kayıtlar mevcut dosyanın sonuna eklenmeli; program yeniden başlatıldığında önceki kayıtlar silinmemelidir.
- Dosya kayıt ve geçmiş okuma işlemleri cihaz sınıfları içinde yapılmamalı, ayrı bir sınıfta (`DosyaKayitServisi`) toplanmalıdır.
- İşlem geçmişi görüntülendiğinde dosya mevcut değilse program hata vererek kapanmamalı, kullanıcıya henüz kayıt bulunmadığı bildirilmelidir.
- Olmayan cihaz kimliği, aynı kimliğin tekrar eklenmesi, geçersiz parlaklık, geçersiz sıcaklık, kapalı cihazı ayarlama, ayarlanamayan cihazı ayarlama, geçersiz menü seçimi, geçersiz senaryo seçimi ve sayı beklenen yere farklı değer girilmesi durumlarında program çalışmaya devam etmelidir.

### Final Kontrol Adımları

1. Lambayı açıp parlaklığı `%70` yapmak.
2. Klimayı açıp sıcaklığı `22 °C` yapmak.
3. Klimaya `35 °C` girmeyi deneyip önceki değerin değişmediğini kontrol etmek.
4. Lambayı kapatıp tekrar açarak parlaklığın `%70` kaldığını kontrol etmek.
5. `Evden Çıkış` senaryosunu çalıştırmak.
6. Lambaların ve klimaların kapandığını, güvenlik sisteminin açıldığını kontrol etmek.
7. İşlem geçmişini görüntülemek.
8. Programı kapatıp tekrar açarak önceki kayıtların dosyada bulunduğunu kontrol etmek.
