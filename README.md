# Bakım Onarım Yönetim Sistemi

Endüstriyel tesisler ve işletmeler için geliştirilmiş, rol tabanlı yetkilendirmeye sahip **Web Tabanlı Arıza ve Bakım Onarım Yönetim Portalı**.

## Proje Amacı
İşletmedeki arıza bildirimlerinin kağıt veya sözlü iletişim yerine tek bir merkezden kayıt altına alınmasını, ilgili bakım personeline veya dış danışmana atanmasını, çözüm sürecinin tarihçe ve fotoğraflarla takip edilmesini ve yönetim metriklerinin izlenmesini sağlar.

## Kullanılan Teknolojiler
* **Backend:** ASP.NET Web Forms (.NET Framework 4.7.2), C#
* **Veritabanı:** Microsoft SQL Server (`bakim_yonetim_web`, `System.Data.SqlClient`)
* **Frontend:** HTML5, CSS3 (`Content/bakim.css`), JavaScript (ES5/ES6), Bootstrap 5, Font Awesome
* **API:** JSON tabanlı REST API (`Api/Arizalar.ashx` — `GET`, `POST`, `PUT`, `DELETE`)
* **Güvenlik:** PBKDF2-SHA256 şifre özetleme (100.000 tur + 16 byte salt), parametreli SQL sorguları, Session tabanlı kimlik doğrulama, rol bazlı erişim kontrolü (`YetkiliSayfa`), CSRF koruması (`ViewStateUserKey`), brute-force kilitleme, KVKK onay & anonimleştirme

## Kullanıcı Rolleri
1. **Personel (`1`):** Arıza kaydı açar, kendi kayıtlarını takip eder, ek bilgi/fotoğraf yükler.
2. **Bakım Onarım Personeli (`2`):** Gelen arızaları görür, iş üstlenir, ilk kontrol ve çözüm bildirimi yapar.
3. **Bakım Onarım Şefi (`3`):** Tüm arızaları yönetir, personel/danışman atar, çözüm onaylar, kullanıcı/rol/yetki/tanım yönetimi yapar, yönetim paneli ve işlem kayıtlarını inceler.
4. **Dış Danışman (`4`):** Kendisine aktarılan arızaları inceler ve değerlendirme/çözüm raporu ekler.

## Kurulum Talimatları

### 1. Gereksinimler
* Windows + Visual Studio 2019 / 2022 (ASP.NET ve web geliştirme iş yükü)
* Microsoft SQL Server (veya SQL Server Express `.\SQLEXPRESS`)

### 2. Veritabanı Kurulumu
1. SQL Server Management Studio (SSMS) ile `.\SQLEXPRESS` sunucusuna bağlanın.
2. `BakimYonetimSistemi/veritabani_kurulum.sql` dosyasını açıp çalıştırın (`F5`). Bu işlem `bakim_yonetim_web` veritabanını, tabloları, trigger'ı, varsayılan yetkileri ve `admin` hesabını oluşturur.
3. *(İsteğe bağlı)* Örnek birimler, ekipmanlar, arıza kodları ve demo kullanıcılar için `BakimYonetimSistemi/veritabani_ornek_veri.sql` dosyasını çalıştırın.
4. Bağlantı ayarını gerekirse `BakimYonetimSistemi/Web.config` içindeki `BakimBaglantisi` bölümünden güncelleyin.

### 3. Uygulamayı Çalıştırma
1. `BakimYonetimSistemi.sln` dosyasını Visual Studio ile açın.
2. `F5` (veya `Ctrl+F5`) ile IIS Express üzerinde çalıştırın.

### Varsayılan Giriş Bilgileri
* **Yönetici (Şef):** `admin` / `Erva123.`
* **Demo Kullanıcılar:** `personel1`, `bakim1`, `bakim2`, `danisman1` / `Bakim.2026`

## Dokümantasyon
* [Gereksinim Analizi Dokümanı (GAD)](docs/GEREKSINIM_ANALIZI.md)
* [API Dokümantasyonu](docs/API_DOKUMANTASYONU.md)
* [Test ve Doğrulama Raporu](docs/TEST_RAPORU.md)
* [Proje Sunumu (HTML Slayt)](docs/PROJE_SUNUMU.html)
