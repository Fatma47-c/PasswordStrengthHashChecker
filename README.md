# Password Strength & SHA-256 Hash Checker

Bu uygulama, C# ile geliştirilen bir **şifre analiz ve SHA-256 hash üretme aracıdır**.  
Kullanıcıdan alınan şifreyi belirli kriterlere göre değerlendirir, güvenlik seviyesini belirler ve şifrenin SHA-256 hash değerini üretir.

## Özellikler
- Şifre gücü skoru (0–6)
- Güvenlik seviyesi: Zayıf / Orta / Güçlü
- Eksik kriterler için öneriler
- Karakter türü kontrol listesi (✓ / ✗)
- SHA-256 hash üretimi
- Yeniden şifre deneme seçeneği
- Renkli terminal çıktısı

## Değerlendirme Kriterleri
- Küçük harf içerme
- Büyük harf içerme
- Rakam içerme
- Özel karakter içerme
- Minimum 8 karakter
- Minimum 12 karakter (bonus)

## Kullanım
Uygulama çalıştırıldıktan sonra kullanıcıdan bir şifre istenir.  
Analiz tamamlandıktan sonra şifrenin:
- Skoru  
- Güvenlik seviyesi  
- Eksik kriter önerileri  
- Kontrol listesi  
- SHA-256 hash değeri  

konsolda görüntülenir. İstenirse yeni bir şifre ile analiz tekrarlanabilir.

## Teknolojiler
- C# (.NET 8)
- Console Application
- System.Security.Cryptography (SHA-256)

## Geliştirici
**Fatmagül ÇELİK**  
Bilgisayar Mühendisliği Öğrencisi   
Siber güvenlik alanına ilgi duyuyorum.