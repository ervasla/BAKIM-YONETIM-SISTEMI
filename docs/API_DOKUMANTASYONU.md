# API Dokümantasyonu

Proje, arıza kayıtlarının programatik olarak okunması, oluşturulması, güncellenmesi ve iptal/silinmesi için JSON tabanlı bir REST API uç noktası sunar.

* **Temel Adres (Endpoint):** `/Api/Arizalar.ashx`
* **Veri Biçimi:** `application/json; charset=utf-8`
* **Kimlik Doğrulama:** Aktif oturum (`ASP.NET_SessionId` çerezi) gerektirir. Oturum yoksa `401 Unauthorized` döner.

---

## Uç Noktalar

### 1. Arıza Listesini Getir (`GET`)
* **İstek:** `GET /Api/Arizalar.ashx` (isteğe bağlı filtre: `?durum=ACIK`)
* **Yetki:** Şef ve Bakım Personeli tüm kayıtları; Personel kendi açtıklarını; Dış Danışman kendisine aktarılanları görür.
* **Başarılı Yanıt (`200 OK`):**
```json
{
  "adet": 1,
  "veriler": [
    {
      "id": 15,
      "talepNo": "ARZ-2026-00015",
      "aciklama": "Hidrolik pres basınç düşüşü tespit edildi.",
      "oncelik": "Acil",
      "durum": "ACIK",
      "birim": "Üretim",
      "ekipmanKodu": "PRS-001",
      "ekipmanAdi": "Hidrolik Pres",
      "arizaKodu": "HID-01",
      "arizaAdi": "Hidrolik Basınç Düşüşü",
      "olusturmaTarihi": "2026-12-24 15:40:00"
    }
  ]
}
```

### 2. Tek Arıza Kaydını Getir (`GET`)
* **İstek:** `GET /Api/Arizalar.ashx?id=15`
* **Yanıtlar:** `200 OK` (tek kayıt JSON), `403 Forbidden` (yetkisiz erişim), `404 Not Found` (kayıt yok).

### 3. Yeni Arıza Kaydı Oluştur (`POST`)
* **İstek:** `POST /Api/Arizalar.ashx`
* **İstek Gövdesi (JSON):**
```json
{
  "birimId": 1,
  "arizaKoduId": 3,
  "ekipmanId": 1,
  "oncelik": "Acil",
  "aciklama": "Ana hatta basınç düşüşü ve yağ kaçağı var.",
  "kartlama": "[KIRMIZI ETİKET] PRS-001"
}
```
* **Başarılı Yanıt (`201 Created`):**
```json
{
  "mesaj": "Arıza kaydı oluşturuldu.",
  "id": 16,
  "talepNo": "ARZ-2026-00016"
}
```
* **Hata Yanıtı (`400 Bad Request`):** Zorunlu alanlar eksikse veya açıklama 10 karakterden kısaysa.

### 4. Arıza Kaydını Güncelle (`PUT`)
* **İstek:** `PUT /Api/Arizalar.ashx?id=16`
* **İstek Gövdesi (JSON):**
```json
{
  "oncelik": "Normal",
  "aciklama": "Basınç kontrol edildi, aciliyeti normale alındı."
}
```
* **Yanıtlar:** `200 OK`, `400 Bad Request`, `403 Forbidden`, `404 Not Found`.

### 5. Arıza Kaydını İptal Et / Kalıcı Sil (`DELETE`)
* **İstek:** `DELETE /Api/Arizalar.ashx?id=16`
* **Yetki:** Yalnızca `Bakım Onarım Şefi` (`403 Forbidden` diğer roller için).
* **Davranış:** Kayıt aktifse durumunu `IPTAL` yapar; zaten `IPTAL` durumundaysa kaydı kalıcı olarak siler.
* **Yanıt (`200 OK`):**
```json
{
  "mesaj": "Arıza kaydı iptal edildi.",
  "id": 16,
  "talepNo": "ARZ-2026-00016"
}
```

---

## HTTP Durum Kodları Özeti
| Kod | Anlam |
| :---: | :--- |
| `200` | İşlem başarılı (`GET`, `PUT`, `DELETE`) |
| `201` | Yeni kayıt oluşturuldu (`POST`) |
| `400` | Geçersiz JSON veya eksik/hatalı alan |
| `401` | Oturum açılmamış |
| `403` | Rol/kayıt yetkisi yetersiz |
| `404` | İstenen arıza kaydı bulunamadı |
| `405` | Desteklenmeyen HTTP metodu |
| `500` | Sunucu hatası |
