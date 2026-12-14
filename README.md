# KÜTÜPHANE REZERVASYON VE KİTAP TAKİP SİSTEMİ

## PROJE HAKKINDA
Bu proje, bir kütüphanede bulunan kitapların ve öğrencilerin takibini yapmak amacıyla C# Programlama Dili ve Windows Forms kullanılarak geliştirilmiş bir "Kütüphane Rezervasyon ve Kitap Takip Sistemi"dir.

## UYGULAMA ÜZERİNDEN YAPILABİLEN İŞLEMLER
 **Kitap Yönetimi**
- Kitap ekleme ve kitap arama 

 **Öğrenci Yönetimi**
- Öğrenci ekleme ve ödünç/iade işlemlerini görüntüleme

 **Kitap Ödünç Verme ve İade Alma**
- Kitap müsaitse ödünç verme
- Kitap meşgulse rezervasyon kuyruğuna ekleme
- Kitap iade alma işlemleri yapılabilmektedir.
- Bekleyen rezervasyon varsa kitabı yalnızca sıradaki öğrenci alabilir.

## KULLANILAN VERİ YAPILARI
 **Linked List (Bağlı Liste)**
- Kitapların tutulması
- Öğrencilerin tutulması
- Öğrencinin mevcut ve geçmiş kitaplarının tutulması için kullanılmıştır.

 **Queue (Kuyruk)**
- Kitaplar için rezervasyon sırasının tutulmasında kullanılmıştır.  

 **Stack (Yığıt)**
- Yapılan işlemlerin (ödünç alma, iade, rezervasyon) loglanması için kullanılmıştır.

 **Bubble Sort**
- En popüler kitapları ödünç alınma sayısına göre sıralamak için kullanılmıştır.

## SİSTEMİN ÇALIŞMA MANTIĞI
 **Kitap Ödünç Alma**
- Eğer kitap müsaitse öğrenci kitabı direkt alır.
- Kitap başka bir öğrencideyse, isteyen öğrenci rezervasyon kuyruğuna eklenir.

 **Kitap İade Etme**
- Öğrenci kitabı iade ettiğinde kitap alınabilir hale gelir.
- Eğer kitap için rezervasyon kuyruğu varsa, sistem kullanıcıyı bilgilendirir.

NOT: Kütüphane sisteminde halihazırda kayıtlı olan öğrenci numarasına veya ISBN numarasına sahip öğrenciler ve kitaplar sisteme tekrar eklenemez.

NOT: Kütüphane sistemi otomatik olarak yapılan her ödünç ve iade işlemlerini "Ana Sayfa"da bulunan Son İşlemler kutucuğuna log mantığı ile kaydeder.

## DOSYA YAPISI

- `kitaplar.txt` → Kitap bilgilerini tutan dosya.
- `ogrenciler.txt` → Öğrenci bilgileri tutan dosya.
- `islemler_log.txt` → Yapılan işlemlerin log kayıtlarını tutan dosya.

Depodaki öğrenci adları ve numaraları uydurmadır.

## UYGULAMA EKRAN GÖRÜNTÜSÜ

 **Açılış Ekranı**
![Açılış Ekranı](images/AcilisEkran.png)
- Bu ekran uygulama açıldığında 2 saniye kadar gözükür sonra otomatik olarak kapanır.

 **Ana Sayfa**
![Ana Sayfa](images/AnaSayfa.png)
- En popüler 5 kitap ve son işlemler burada görünür.

 **Kitap İşlemleri**
![Kitap İşlemleri](images/KitapIslemleri.png)
- Bu ekranda Kitap ekleme ve kitap arama işlemleri yapılır.

 **Öğrenci İşlemleri**
![Öğrenci İşlemleri](images/OgrenciIslemleri.png)
- Öğrenci ekleme ve öğrencinin kitaplarını görüntüleme ekranıdır.

 **Ödünç İade İşlemleri**
![Ödünç İade İşlemleri](images/OduncIadeIslemleri.png)
- Ödünç verme, iade alma ve rezervasyon işlemleri burada yapılır.


## Geliştirici Bilgileri
- Ad Soyad: Berke Altın