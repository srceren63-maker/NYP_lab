Cihaz ekleme, listeleme, açma, kapatma ve ayarlama özellikleri çalışmaya devam eder. Başarılı her işlemden sonra IBildirimServisi üzerinden bildirim gönderilir.

Sorular

CihazYoneticisi neden oluşturuldu? Hafta 2'de Program sınıfı hem menüyü hem cihaz listesini hem de cihaz işlemlerini yönetiyordu. Cihaz yönetimi (ekleme, bulma, listeleme, açma, kapatma, ayarlama) ve bildirim gönderme işi CihazYoneticisi sınıfına taşındı. Böylece Program yalnızca menüyle ilgilenir, cihazlar yalnızca kendi durumunu tutar.

CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir? Yönetici yalnızca IBildirimServisi arayüzünü tanır, bildirimin konsola mı SMS'e mi gittiğini bilmez. Doğrudan KonsolBildirimServisi'ne bağlı olsaydı SMS gibi yeni bir yöntem eklemek için CihazYoneticisi kodunu değiştirmek gerekirdi. Şimdi yeni bir IBildirimServisi sınıfı yazmak yeterlidir.

Bildirim servisi neden constructor üzerinden verilmektedir? Servisi sınıf içinde new ile oluşturmak yöneticiyi o sınıfa sabitler. Constructor üzerinden dışarıdan verildiğinde (Dependency Injection) kullanılacak servis Main içinde tek satırda seçilir, yönetici değişmez. Ayrıca servis zorunlu hale gelir; null verilirse sınıf oluşturulurken hata alınır.

Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları nedir?

Prensip	Projedeki karşılığı	Amacı
S — Single Responsibility	CihazYoneticisi cihazları yönetir, KonsolBildirimServisi bildirim yazar, Lamba/Klima/GuvenlikSistemi yalnızca kendi durumunu yönetir, Program yalnızca menüyü gösterir.	Her sınıfın tek bir değişme sebebi olsun.
O — Open/Closed	Yeni bir bildirim yöntemi (SMS vb.) yeni bir IBildirimServisi sınıfı eklenerek yapılır; CihazYoneticisi değişmez.	Var olan kodu bozmadan genişletebilmek.
L — Liskov Substitution	Lamba, Klima, GuvenlikSistemi birer Cihaz olarak listede tutulur ve açma/kapatma gibi işlemlerde birbirinin yerine sorunsuz kullanılır.	Alt sınıflar, üst sınıfın yerine geçtiğinde davranış bozulmasın.
I — Interface Segregation	IAyarlanabilir yalnızca ayar yapılabilen cihazlara uygulanır; GuvenlikSistemi kullanmadığı AyarYap metodunu uygulamak zorunda kalmaz. IBildirimServisi tek bir metot içerir.	Sınıflar ihtiyaç duymadığı metotlara bağımlı olmasın.
D — Dependency Inversion	CihazYoneticisi somut sınıfa değil IBildirimServisi soyutlamasına bağlıdır ve servis constructor ile verilir.	Üst seviye sınıflar, alt seviye detaylara bağımlı olmasın.
