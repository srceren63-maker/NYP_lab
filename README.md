## Hafta 2 Geliştirmeleri ve Mimari Kararlar

* *Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?*
  Doğrudan nesne üretilebilen somut (concrete) bir sınıf olmaktan çıkarılıp ortak özellikleri (Kimlik, Ad, AcikMi) ve temel davranışları (Ac(), Kapat()) barındıran *abstract (soyut)* bir temel sınıfa dönüştürüldü. Ayrıca alt sınıfların kendi özelliklerini ekrana yazdırabilmesi için BilgileriGoster() metodu *virtual* olarak tanımlanarak çok biçimlilik (polymorphism) sağlandı.

* *Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?*
  Her cihaz türünün kendine özgü durum bilgileri ve iş kuralları bulunduğu için (örneğin lambanın Parlaklık değeri 1-100 aralığında, klimanın Sıcaklık değeri 16-30 °C aralığında tutulurken güvenlik sisteminin yalnızca açık/kapalı durumu olması) Tek Sorumluluk Prensibi (SRP) gereği ayrı sınıflar olarak tasarlandı.

* *IAyarlanabilir neden yalnızca Lamba ve Klima sınıflarında kullanıldı?*
  Sayısal bir değerle seviye ayarı yapılabilen cihazlar yalnızca lamba (parlaklık) ve klimadır (sıcaklık). GuvenlikSistemi sadece açılıp kapatılabilen bir cihaz olduğu ve sayısal bir ayar parametresi gerektirmediği için bu arayüzü (interface) uygulamak zorunda bırakılmadı (Arayüz Ayrımı Prensibi - ISP).
```[cite: 1, 2]
