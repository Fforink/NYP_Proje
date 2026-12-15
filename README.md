Proje Amacı:
	Evdeki dijital cihazların kontrolünü sağlayabilen bir konsol uygulaması tasarımı.

Temel Özellikleri:
	- Cihaz ekleme (Lamba, Klima, Güvenlik Sistemi)
	- Cihazların açık/kapalı durumunu kontrol etme
	- Ayarlanabilir cihazlara ayar verme (lamba parlaklığı, klima sıcaklığı)
	- Senaryo çalıştırma (Gece Senaryosu, Çıkış Senaryosu)
	- Yapılan işlemleri islem_gecmisi.txt dosyasına kaydetme ve geçmişi görüntüleme

Kullanılan OOP Kavramları:
	- Class 
	- Soyutlama 
	- Kalıtım 
	- Kapsülleme
	- Polymorphism
	- Interface

Kullanılan SOLID Prensipleri:
	- Single Responsibility:Cihaz yönetimi CihazYonetici sınıfında yapılması.
	- Open/Closed
	- Interface Segregation: Yalnızca ayarlanabilen cihazlar IAyarlanabilir arayüzünü uygular
	- Dependency Inversion: CihazYonetici, bildirim servisini somut sınıf yerine IBildirimServisi arayüzü üzerinden alması.

Program Nasıl Çalıştırılır:
	Program çalıştırıldığında ekranda bir menü verilir ve kullanıcı yapmak istediği işlemin numarasını girer, program da seçilen işlemi gerçekleştirir. Geçersiz bir seçim girildiğinde kullanıcıdan tekrar giriş yapması istenir. Programdan çıkmak için 0 seçilir.
