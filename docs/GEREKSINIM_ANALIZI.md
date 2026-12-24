# Gereksinim Analizi Dokümanı (GAD)

## 1. Projenin Amacı
**Bakım Onarım Yönetim Sistemi**, bir işletmede meydana gelen makine, elektrik, bina/tesisat ve yazılım arızalarının bildirilmesinden çözülüp kapatılmasına kadar geçen tüm yaşam döngüsünü dijital ortamda yönetmek amacıyla geliştirilmiş web tabanlı bir uygulamadır.

## 2. Hedef Kullanıcı Grubu ve Roller
Sistem, kurum içi ve kurum dışı **4 farklı kullanıcı rolüne** hizmet eder:

| Rol ID | Rol Adı | Sorumluluklar |
| :---: | :--- | :--- |
| `1` | **Personel** | Arıza kaydı oluşturma, kendi bildirdiği arızaları takip etme, ek bilgi/fotoğraf ekleme. |
| `2` | **Bakım Onarım Personeli** | Gelen arızaları üstlenme, inceleme başlatma, arıza sebebi ve yapılan işlemi bildirerek çözme. |
| `3` | **Bakım Onarım Şefi** | Tüm arızaları izleme, personel/danışman atama, çözümü onaylayıp kapatma, kullanıcı/yetki/tanım yönetimi, raporlama. |
| `4` | **Dış Danışman** | Kurum içinde çözülemeyip kendisine aktarılan arızalara teknik değerlendirme ve çözüm yazma. |

## 3. Temel Fonksiyonel Gereksinimler
1. **Kimlik Doğrulama ve Oturum Yönetimi:** Kullanıcı adı/şifre ile giriş, ilk girişte şifre değişimi ve KVKK aydınlatma metni onayı.
2. **Arıza Kaydı Oluşturma:** Birim seçimi → birime göre filtrelenen ekipman seçimi → ekipmana göre filtrelenen arıza türü → öncelik (Normal/Acil) ve tarihe göre otomatik renk kodlu etiket (Kırmızı/Sarı Etiket) → fotoğraf yükleme.
3. **Arıza Yaşam Döngüsü:** `ACIK` → `ATANDI` → `INCELENIYOR` → `DEVAM_EDIYOR` / `DANISMANDA` → `COZULDU` → `KAPATILDI` (veya `IPTAL`).
4. **Bildirim Sistemi:** Atama, acil kayıt, çözüm, şifre talebi gibi olaylarda ilgili rollere/kişilere uygulama içi bildirim gönderilmesi.
5. **Dinamik Rol-Ekran Yetkilendirmesi:** Şef tarafından `Yetki Yönetimi` ekranından rollerin erişebileceği sayfaların düzenlenebilmesi.
6. **Tanım Yönetimi:** Birimler, Ekipmanlar ve Arıza Kodları için ekleme, düzenleme, pasife alma ve sayfa içi detay önizleme.
7. **Veri Yaşam Döngüsü ve KVKK:** Pasife alınan kullanıcıların anonimleştirilmesi ve 7 gün sonra kalıcı silinmesi; iptal edilen arızaların 7 gün sonra kalıcı silinmesi; 2 yıldan eski işlem kayıtlarının temizlenebilmesi.
8. **REST API Desteği:** Arıza kayıtları için JSON formatında `GET`, `POST`, `PUT`, `DELETE` uç noktaları.

## 4. Fonksiyonel Olmayan Gereksinimler ve Güvenlik Kısıtları
* **Güvenlik:** Şifreler PBKDF2-SHA256 (100.000 iterasyon + salt) ile saklanır. Tüm SQL sorguları parametrelidir.
* **Yetki Sınırları:** Her korumalı sayfa `YetkiliSayfa` üzerinden oturum ve ekran yetkisi denetler; kayıt bazlı erişimde personel yalnızca kendi kayıtlarını görür.
* **Kullanılabilirlik:** Masaüstü, tablet ve mobil cihazlara uyumlu responsive arayüz; geri dönüşlerde güncel veri yüklemesi.
