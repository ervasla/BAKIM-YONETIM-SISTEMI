# Test ve Doğrulama Raporu

Bu belge, **Bakım Onarım Yönetim Sistemi** üzerinde gerçekleştirilen fonksiyonel, doğrulama, güvenlik ve hata yönetimi testlerini özetler.

## 1. Kimlik Doğrulama ve Güvenlik Testleri
| Test No | Senaryo | Beklenen Sonuç | Durum |
| :---: | :--- | :--- | :---: |
| `SEC-01` | Geçersiz şifre ile 5 kez üst üste giriş denemesi | Hesap 15 dakika kilitlenir (`KILIT_BITIS`), `HESAP_KILITLENDI` logu yazılır. | ✅ Başarılı |
| `SEC-02` | Kullanıcı adı alanına SQL Injection (`' OR 1=1 --`) girilmesi | Parametreli sorgu sayesinde sorgu manipüle edilemez, `Kullanıcı adı veya şifre hatalı` döner. | ✅ Başarılı |
| `SEC-03` | Personel rolü ile `/YetkiYonetimi` adresinin doğrudan açılması | `YetkiliSayfa` engeller, `/Ozetim?yetki=yok` adresine yönlendirir ve `YETKISIZ_ERISIM` loglar. | ✅ Başarılı |
| `SEC-04` | Oturum açmadan `/Api/Arizalar.ashx` veya `/Foto.ashx?id=1` çağrılması | API `401 Unauthorized` JSON döner; fotoğraf handler'ı `404` döner. | ✅ Başarılı |

## 2. Form ve Girdi Doğrulama (Input Validation) Testleri
| Test No | Senaryo | Beklenen Sonuç | Durum |
| :---: | :--- | :--- | :---: |
| `VAL-01` | Yeni kullanıcı formunda geçersiz telefon veya `@` sonrası noktasız e-posta girilmesi | Sunucu tarafı doğrulama hata mesajı gösterir, kayıt oluşturulmaz. | ✅ Başarılı |
| `VAL-02` | Kullanıcı adında Türkçe karakter (`aydın.makine`) kullanılması | Türkçe harflere izin veren regex ile sorunsuz kaydedilir. | ✅ Başarılı |
| `VAL-03` | Arıza formunda açıklama 10 karakterden kısa bırakılıp gönderilmesi | Hata uyarısı gösterilir, kayıt açılmaz. | ✅ Başarılı |
| `VAL-04` | Arıza formunda Birim ve Ekipman değiştirilmesi | Ekipman listesi birime göre, arıza türleri ekipmana göre filtrelenir. | ✅ Başarılı |

## 3. İş Akışı ve CRUD Testleri
| Test No | Senaryo | Beklenen Sonuç | Durum |
| :---: | :--- | :--- | :---: |
| `CRUD-01` | Yeni arıza kaydı açma (`ArizaTalepFormu`) | `TALEPLER` ve `TALEP_HAREKETLERI` transaction içinde oluşturulur, `ARZ-2026-XXXXX` atanır. | ✅ Başarılı |
| `CRUD-02` | Personele atama ve `Geri dön` yapılması | Atanan personel güncellenir, geri dönüldüğünde liste önbelleksiz yenilenir. | ✅ Başarılı |
| `CRUD-03` | İkinci durum bildiriminde arıza sebebi alanı | İlk bildirimde girilen sebep üstte özetlenir, tekrar kutusu gizlenir. | ✅ Başarılı |
| `CRUD-04` | İptal edilmiş arızanın Şef tarafından kalıcı silinmesi | Kayıt, hareketler ve diskteki fotoğraflar silinir; `ARIZA_SILINDI` loglanır. | ✅ Başarılı |
| `CRUD-05` | Tanımlar ekranlarında sayı rozetlerine tıklanması | Yeni sayfa açılmadan sayfa içi modal içinde ilgili ekipman/arıza tablosu açılır. | ✅ Başarılı |

## 4. API Testleri (`/Api/Arizalar.ashx`)
| Test No | Senaryo | Beklenen Sonuç | Durum |
| :---: | :--- | :--- | :---: |
| `API-01` | Oturum açmadan `GET /Api/Arizalar.ashx` isteği gönderilmesi | `401 Unauthorized` HTTP kodu ve JSON hata mesajı döner. | ✅ Başarılı |
| `API-02` | Giriş yapılmış oturumla `GET /Api/Arizalar.ashx` ve `?id=...` | `200 OK` ile JSON formatında arıza listesi / tek kayıt döner. | ✅ Başarılı |
| `API-03` | `POST /Api/Arizalar.ashx` ile eksik veya 10 karakterden kısa açıklama | `400 Bad Request` ile doğrulama hatası JSON döner; geçerli JSON ile `201 Created` döner. | ✅ Başarılı |
| `API-04` | `PUT /Api/Arizalar.ashx?id=...` ile güncelleme | Yetkili kullanıcıda `200 OK`, yetkisizde `403 Forbidden`, olmayan kayıtta `404 Not Found` döner. | ✅ Başarılı |
| `API-05` | `DELETE /Api/Arizalar.ashx?id=...` ile iptal/silme | Personel rolünde `403 Forbidden`, Şef rolünde `200 OK` döner. | ✅ Başarılı |

## 5. Derleme (Build) Doğrulaması
* **Araç:** MSBuild (Visual Studio / .NET Framework 4.7.2, `Debug` yapılandırması)
* **Sonuç:** `BakimYonetimSistemi.dll` uyarısız ve hatasız derlendi (`Exit code: 0`).
