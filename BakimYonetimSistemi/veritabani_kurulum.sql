-- =====================================================================
--  BAKIM ONARIM YÖNETİM SİSTEMİ - VERİTABANI KURULUM BETİĞİ (SQL Server)
-- =====================================================================
--  SQL Server Management Studio (SSMS) ile:
--    1. Sunucuya bağlanın (Windows Authentication).
--    2. Bu dosyayı açın (File > Open > File) ve Execute (F5) ile çalıştırın.
--    3. Ardından veritabani_ornek_veri.sql dosyasını aynı şekilde çalıştırın.
--  Betik tekrar çalıştırılabilir; var olan tablo ve kayıtlara dokunmaz.
--  Not: Tablo/kolon adlarında Türkçe I/İ sorunu yaşanmaması için veritabanı
--  Latin1_General_CI_AS ile, metin kolonları ise Turkish_CI_AS ile oluşturulur.
-- =====================================================================

IF DB_ID(N'bakim_yonetim_web') IS NULL
    CREATE DATABASE bakim_yonetim_web COLLATE Latin1_General_CI_AS;
GO

USE bakim_yonetim_web;
GO

-- ROLLER: Sistemdeki sabit kullanıcı tipleri
IF OBJECT_ID(N'dbo.ROLLER', N'U') IS NULL
CREATE TABLE ROLLER (
    ROL_ID     INT PRIMARY KEY,
    ROL_KODU   NVARCHAR(30) COLLATE Turkish_CI_AS  NOT NULL UNIQUE,
    ROL_ADI    NVARCHAR(100) COLLATE Turkish_CI_AS NOT NULL,
    ACIKLAMA   NVARCHAR(255) COLLATE Turkish_CI_AS NULL
);

-- EKRANLAR: Yetkilendirilebilen sayfalar
IF OBJECT_ID(N'dbo.EKRANLAR', N'U') IS NULL
CREATE TABLE EKRANLAR (
    EKRAN_ID       INT IDENTITY(1,1) PRIMARY KEY,
    EKRAN_KODU     NVARCHAR(50) COLLATE Turkish_CI_AS  NOT NULL UNIQUE,
    EKRAN_ADI      NVARCHAR(100) COLLATE Turkish_CI_AS NOT NULL,
    URL            NVARCHAR(150) COLLATE Turkish_CI_AS NOT NULL,
    IKON           NVARCHAR(50) COLLATE Turkish_CI_AS  NULL,
    GRUP           NVARCHAR(50) COLLATE Turkish_CI_AS  NOT NULL,
    SIRA           INT NOT NULL DEFAULT 0,
    MENUDE_GOSTER  BIT NOT NULL DEFAULT 1
);

-- ROL_EKRAN_YETKI: Hangi rol hangi ekranı görebilir (Bakım Onarım Şefi belirler)
IF OBJECT_ID(N'dbo.ROL_EKRAN_YETKI', N'U') IS NULL
CREATE TABLE ROL_EKRAN_YETKI (
    ROL_ID    INT NOT NULL,
    EKRAN_ID  INT NOT NULL,
    CONSTRAINT PK_ROL_EKRAN_YETKI PRIMARY KEY (ROL_ID, EKRAN_ID),
    CONSTRAINT FK_YETKI_ROL   FOREIGN KEY (ROL_ID)   REFERENCES ROLLER(ROL_ID),
    CONSTRAINT FK_YETKI_EKRAN FOREIGN KEY (EKRAN_ID) REFERENCES EKRANLAR(EKRAN_ID) ON DELETE CASCADE
);

IF OBJECT_ID(N'dbo.BIRIMLER', N'U') IS NULL
CREATE TABLE BIRIMLER (
    Birim_id     INT IDENTITY(1,1) PRIMARY KEY,
    Birim_adi    NVARCHAR(150) COLLATE Turkish_CI_AS NOT NULL,
    Kayit_durum  BIT NOT NULL DEFAULT 1
);

IF OBJECT_ID(N'dbo.EKIPMANLAR', N'U') IS NULL
CREATE TABLE EKIPMANLAR (
    Ekipman_id    INT IDENTITY(1,1) PRIMARY KEY,
    Ekipman_kodu  NVARCHAR(50) COLLATE Turkish_CI_AS  NOT NULL,
    Ekipman_adi   NVARCHAR(150) COLLATE Turkish_CI_AS NOT NULL,
    Birim_id      INT NULL,
    Konum         NVARCHAR(150) COLLATE Turkish_CI_AS NULL,
    Kayit_durum   BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_EKIPMAN_BIRIM FOREIGN KEY (Birim_id) REFERENCES BIRIMLER(Birim_id)
);

IF OBJECT_ID(N'dbo.ARIZA_KODLARI', N'U') IS NULL
CREATE TABLE ARIZA_KODLARI (
    Ariza_id     INT IDENTITY(1,1) PRIMARY KEY,
    Ariza_kodu   NVARCHAR(50) COLLATE Turkish_CI_AS  NOT NULL,
    Ariza_adi    NVARCHAR(150) COLLATE Turkish_CI_AS NOT NULL,
    Kayit_durum  BIT NOT NULL DEFAULT 1
);

-- KULLANICI: Şifreler yalnızca PBKDF2-SHA256 özeti (hash) olarak saklanır.
-- KVKK veri minimizasyonu gereği T.C. kimlik numarası tutulmaz.
IF OBJECT_ID(N'dbo.KULLANICI', N'U') IS NULL
CREATE TABLE KULLANICI (
    KULLANICI_ID         INT IDENTITY(1,1) PRIMARY KEY,
    KULLANICI_ADI        NVARCHAR(50) COLLATE Turkish_CI_AS  NOT NULL UNIQUE,
    SIFRE_HASH           NVARCHAR(255) COLLATE Turkish_CI_AS NOT NULL,
    ADI                  NVARCHAR(100) COLLATE Turkish_CI_AS NOT NULL,
    SOYADI               NVARCHAR(100) COLLATE Turkish_CI_AS NOT NULL,
    EPOSTA               NVARCHAR(150) COLLATE Turkish_CI_AS NULL,
    TELEFON              NVARCHAR(20) COLLATE Turkish_CI_AS  NULL,
    ROL_ID               INT NOT NULL,
    BIRIM_ID             INT NULL,
    FIRMA_ADI            NVARCHAR(150) COLLATE Turkish_CI_AS NULL,
    UZMANLIK             NVARCHAR(150) COLLATE Turkish_CI_AS NULL,
    SIFRE_DEGISMELI      BIT NOT NULL DEFAULT 1,
    HATALI_GIRIS_SAYISI  INT NOT NULL DEFAULT 0,
    KILIT_BITIS          DATETIME NULL,
    SON_GIRIS            DATETIME NULL,
    KAYIT_DURUM              BIT NOT NULL DEFAULT 1,
    ANONIMLESTIRILDI         BIT NOT NULL DEFAULT 0,
    ANONIMLESTIRME_TARIHI    DATETIME NULL,
    OLUSTURMA_TARIHI         DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_KULLANICI_ROL   FOREIGN KEY (ROL_ID)   REFERENCES ROLLER(ROL_ID),
    CONSTRAINT FK_KULLANICI_BIRIM FOREIGN KEY (BIRIM_ID) REFERENCES BIRIMLER(Birim_id)
);

-- [VERİTABANI - PK & FK] IS_TALEBI_ID IDENTITY Primary Key; birim, ekipman, arıza kodu ve kullanıcılar Foreign Key ile bağlıdır
-- TALEPLER: Arıza kayıtları
-- DURUM: ACIK, ATANDI, INCELENIYOR, DEVAM_EDIYOR, DANISMANDA, COZULDU, KAPATILDI, IPTAL
IF OBJECT_ID(N'dbo.TALEPLER', N'U') IS NULL
CREATE TABLE TALEPLER (
    IS_TALEBI_ID           INT IDENTITY(1,1) PRIMARY KEY,
    IS_TALEP_NO            NVARCHAR(20) COLLATE Turkish_CI_AS NOT NULL,
    TALEP_EDILEN_BIRIM_ID  INT NULL,
    ACIKLAMA               NVARCHAR(MAX) COLLATE Turkish_CI_AS NOT NULL,
    KARTLAMA_ACIKLAMASI    NVARCHAR(MAX) COLLATE Turkish_CI_AS NULL,
    BEKLENEN_BAKIM_TARIHI  DATE NULL,
    TALEP_TARIHI           DATE NULL,
    TALEP_SAATI            TIME(0) NULL,
    ARIZA_KODU_ID          INT NULL,
    EKIPMAN_ID             INT NULL,
    ONCELIK_DURUMU         NVARCHAR(20) COLLATE Turkish_CI_AS NOT NULL DEFAULT N'Normal',
    EKIPMAN_DURUMU         NVARCHAR(20) COLLATE Turkish_CI_AS NULL,
    UNITE_DURUMU           NVARCHAR(20) COLLATE Turkish_CI_AS NULL,
    DURUM                  NVARCHAR(20) COLLATE Turkish_CI_AS NOT NULL DEFAULT N'ACIK',
    OLUSTURAN_ID           INT NULL,
    ATANAN_PERSONEL_ID     INT NULL,
    DANISMAN_ID            INT NULL,
    OLUSTURMA_TARIHI       DATETIME NOT NULL DEFAULT GETDATE(),
    ATAMA_TARIHI           DATETIME NULL,
    COZUM_TARIHI           DATETIME NULL,
    KAPANIS_TARIHI         DATETIME NULL,
    SON_GUNCELLEME         DATETIME NOT NULL DEFAULT GETDATE(),
    KAYIT_DURUMU           BIT NOT NULL DEFAULT 1,
    INDEX IX_TALEP_DURUM (DURUM),
    INDEX IX_TALEP_OLUSTURAN (OLUSTURAN_ID),
    INDEX IX_TALEP_ATANAN (ATANAN_PERSONEL_ID),
    INDEX IX_TALEP_DANISMAN (DANISMAN_ID),
    CONSTRAINT FK_TALEP_BIRIM     FOREIGN KEY (TALEP_EDILEN_BIRIM_ID) REFERENCES BIRIMLER(Birim_id),
    CONSTRAINT FK_TALEP_ARIZA     FOREIGN KEY (ARIZA_KODU_ID)         REFERENCES ARIZA_KODLARI(Ariza_id),
    CONSTRAINT FK_TALEP_EKIPMAN   FOREIGN KEY (EKIPMAN_ID)            REFERENCES EKIPMANLAR(Ekipman_id),
    CONSTRAINT FK_TALEP_OLUSTURAN FOREIGN KEY (OLUSTURAN_ID)          REFERENCES KULLANICI(KULLANICI_ID),
    CONSTRAINT FK_TALEP_ATANAN    FOREIGN KEY (ATANAN_PERSONEL_ID)    REFERENCES KULLANICI(KULLANICI_ID),
    CONSTRAINT FK_TALEP_DANISMAN  FOREIGN KEY (DANISMAN_ID)           REFERENCES KULLANICI(KULLANICI_ID)
);

-- TALEP_HAREKETLERI: Arıza kaydının tüm geçmişi (kim, ne zaman, ne yaptı)
IF OBJECT_ID(N'dbo.TALEP_HAREKETLERI', N'U') IS NULL
CREATE TABLE TALEP_HAREKETLERI (
    HAREKET_ID     INT IDENTITY(1,1) PRIMARY KEY,
    IS_TALEBI_ID   INT NOT NULL,
    KULLANICI_ID   INT NULL,
    ISLEM_TURU     NVARCHAR(30) COLLATE Turkish_CI_AS NOT NULL,
    ESKI_DURUM     NVARCHAR(20) COLLATE Turkish_CI_AS NULL,
    YENI_DURUM     NVARCHAR(20) COLLATE Turkish_CI_AS NULL,
    ARIZA_SEBEBI   NVARCHAR(MAX) COLLATE Turkish_CI_AS NULL,
    ACIKLAMA       NVARCHAR(MAX) COLLATE Turkish_CI_AS NULL,
    IC_YAZISMA     BIT NOT NULL DEFAULT 0,
    TARIH          DATETIME NOT NULL DEFAULT GETDATE(),
    INDEX IX_HAREKET_TALEP (IS_TALEBI_ID),
    CONSTRAINT FK_HAREKET_TALEP     FOREIGN KEY (IS_TALEBI_ID) REFERENCES TALEPLER(IS_TALEBI_ID),
    CONSTRAINT FK_HAREKET_KULLANICI FOREIGN KEY (KULLANICI_ID) REFERENCES KULLANICI(KULLANICI_ID)
);

-- TALEP_FOTOGRAFLARI: Dosyalar App_Data altında tutulur, doğrudan URL ile erişilemez
IF OBJECT_ID(N'dbo.TALEP_FOTOGRAFLARI', N'U') IS NULL
CREATE TABLE TALEP_FOTOGRAFLARI (
    FOTO_ID        INT IDENTITY(1,1) PRIMARY KEY,
    IS_TALEBI_ID   INT NOT NULL,
    HAREKET_ID     INT NULL,
    DOSYA_ADI      NVARCHAR(100) COLLATE Turkish_CI_AS NOT NULL,
    YUKLEYEN_ID    INT NULL,
    TARIH          DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_FOTO_TALEP   FOREIGN KEY (IS_TALEBI_ID) REFERENCES TALEPLER(IS_TALEBI_ID),
    CONSTRAINT FK_FOTO_HAREKET FOREIGN KEY (HAREKET_ID)   REFERENCES TALEP_HAREKETLERI(HAREKET_ID)
);

IF OBJECT_ID(N'dbo.BILDIRIMLER', N'U') IS NULL
CREATE TABLE BILDIRIMLER (
    BILDIRIM_ID    INT IDENTITY(1,1) PRIMARY KEY,
    KULLANICI_ID   INT NOT NULL,
    IS_TALEBI_ID   INT NULL,
    MESAJ          NVARCHAR(500) COLLATE Turkish_CI_AS NOT NULL,
    OKUNDU         BIT NOT NULL DEFAULT 0,
    TARIH          DATETIME NOT NULL DEFAULT GETDATE(),
    INDEX IX_BILDIRIM_KULLANICI (KULLANICI_ID, OKUNDU),
    CONSTRAINT FK_BILDIRIM_KULLANICI FOREIGN KEY (KULLANICI_ID) REFERENCES KULLANICI(KULLANICI_ID)
);

-- KVKK_ONAYLARI: Aydınlatma metninin okunduğuna dair kayıt (sürüm, tarih, IP)
IF OBJECT_ID(N'dbo.KVKK_ONAYLARI', N'U') IS NULL
CREATE TABLE KVKK_ONAYLARI (
    ONAY_ID        INT IDENTITY(1,1) PRIMARY KEY,
    KULLANICI_ID   INT NOT NULL,
    METIN_SURUMU   NVARCHAR(20) COLLATE Turkish_CI_AS NOT NULL,
    IP_ADRESI      NVARCHAR(45) COLLATE Turkish_CI_AS NULL,
    ONAY_TARIHI    DATETIME NOT NULL DEFAULT GETDATE(),
    INDEX IX_KVKK_KULLANICI (KULLANICI_ID, METIN_SURUMU),
    CONSTRAINT FK_KVKK_KULLANICI FOREIGN KEY (KULLANICI_ID) REFERENCES KULLANICI(KULLANICI_ID)
);

-- ISLEM_KAYITLARI: Güvenlik ve KVKK için işlem günlüğü
IF OBJECT_ID(N'dbo.ISLEM_KAYITLARI', N'U') IS NULL
CREATE TABLE ISLEM_KAYITLARI (
    LOG_ID         BIGINT IDENTITY(1,1) PRIMARY KEY,
    KULLANICI_ID   INT NULL,
    KULLANICI_ADI  NVARCHAR(50) COLLATE Turkish_CI_AS NULL,
    ISLEM          NVARCHAR(50) COLLATE Turkish_CI_AS NOT NULL,
    DETAY          NVARCHAR(500) COLLATE Turkish_CI_AS NULL,
    IP_ADRESI      NVARCHAR(45) COLLATE Turkish_CI_AS NULL,
    TARIH          DATETIME NOT NULL DEFAULT GETDATE(),
    INDEX IX_LOG_TARIH (TARIH)
);
GO

-- [VERİTABANI - TRIGGER] Kayıt her güncellendiğinde SON_GUNCELLEME tarihini otomatik yeniler
-- TALEPLER tablosunda bir kayıt güncellendiğinde SON_GUNCELLEME otomatik yenilenir
CREATE OR ALTER TRIGGER TR_TALEPLER_SON_GUNCELLEME ON TALEPLER
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(SON_GUNCELLEME) RETURN;
    UPDATE T SET SON_GUNCELLEME = GETDATE()
    FROM TALEPLER T INNER JOIN inserted i ON i.IS_TALEBI_ID = T.IS_TALEBI_ID;
END;
GO

-- ============================ SABİT VERİLER ============================

INSERT INTO ROLLER (ROL_ID, ROL_KODU, ROL_ADI, ACIKLAMA)
SELECT v.ROL_ID, v.ROL_KODU, v.ROL_ADI, v.ACIKLAMA
FROM (VALUES
 (1, N'PERSONEL',        N'Personel',               N'Arıza kaydı oluşturur ve kendi kayıtlarını takip eder'),
 (2, N'BAKIM_PERSONELI', N'Bakım Onarım Personeli', N'Gelen arızaların ilk kontrolünü yapar, çözüm bildirir'),
 (3, N'SEF',             N'Bakım Onarım Şefi',      N'Sistem yöneticisi; kullanıcı, yetki ve tüm kayıtları yönetir'),
 (4, N'DANISMAN',        N'Dış Danışman',           N'Kendisine aktarılan arızalar için çözüm desteği verir')
) v (ROL_ID, ROL_KODU, ROL_ADI, ACIKLAMA)
WHERE NOT EXISTS (SELECT 1 FROM ROLLER r WHERE r.ROL_ID = v.ROL_ID);

INSERT INTO EKRANLAR (EKRAN_KODU, EKRAN_ADI, URL, IKON, GRUP, SIRA, MENUDE_GOSTER)
SELECT v.EKRAN_KODU, v.EKRAN_ADI, v.URL, v.IKON, v.GRUP, v.SIRA, v.MENUDE_GOSTER
FROM (VALUES
 (N'ANASAYFA',         N'Ana Sayfa',             N'~/Anasayfa',          N'fa-house',               N'Genel',    1, 1),
 (N'OZET',             N'Özetim',                N'~/Ozetim',            N'fa-gauge-high',          N'Genel',    2, 1),
 (N'ARIZA_BILDIR',     N'Arıza Bildir',          N'~/ArizaTalepFormu',   N'fa-circle-plus',         N'Arıza',   10, 1),
 (N'TALEPLERIM',       N'Bildirdiğim Arızalar',  N'~/Taleplerim',        N'fa-list-check',          N'Arıza',   11, 1),
 (N'GELEN_ARIZALAR',   N'Gelen Arızalar',        N'~/GelenArizalar',     N'fa-inbox',               N'Bakım',   20, 1),
 (N'ISLERIM',          N'Bana Aktarılanlar',     N'~/Islerim',           N'fa-screwdriver-wrench',  N'Bakım',   21, 1),
 (N'DANISMAN_ISLERIM', N'Danışmana Aktarılanlar', N'~/DanismanIslerim',  N'fa-handshake',           N'Danışman',30, 1),
 (N'YONETIM_PANELI',   N'Yönetim Paneli',        N'~/YonetimPaneli',     N'fa-chart-line',          N'Yönetim', 40, 1),
 (N'TUM_ARIZALAR',     N'Tüm Arızalar',          N'~/ArizaTakipListesi', N'fa-table-list',          N'Yönetim', 41, 1),
 (N'KULLANICILAR',     N'Kullanıcılar',          N'~/KullaniciListesi',  N'fa-users',               N'Yönetim', 42, 1),
 (N'YETKILER',         N'Yetki Yönetimi',        N'~/YetkiYonetimi',     N'fa-user-shield',         N'Yönetim', 43, 1),
 (N'ISLEM_KAYITLARI',  N'İşlem Kayıtları',       N'~/IslemKayitlari',    N'fa-clock-rotate-left',   N'Yönetim', 44, 1),
 (N'BIRIMLER',         N'Birimler',              N'~/Birimler',          N'fa-building',            N'Tanımlar',50, 1),
 (N'EKIPMANLAR',       N'Ekipmanlar',            N'~/Ekipmanlar',        N'fa-gears',               N'Tanımlar',51, 1),
 (N'ARIZA_KODLARI',    N'Arıza Kodları',         N'~/ArizaKodlari',      N'fa-barcode',             N'Tanımlar',52, 1),
 (N'ARIZA_DETAY',      N'Arıza Detayı',          N'~/ArizaTalepDetay',   N'fa-file-lines',          N'Genel',   90, 0),
 (N'BILDIRIMLER',      N'Bildirimler',           N'~/Bildirimler',       N'fa-bell',                N'Genel',   91, 0),
 (N'PROFIL',           N'Profilim',              N'~/Profil',            N'fa-user',                N'Genel',   92, 0)
) v (EKRAN_KODU, EKRAN_ADI, URL, IKON, GRUP, SIRA, MENUDE_GOSTER)
WHERE NOT EXISTS (SELECT 1 FROM EKRANLAR e WHERE e.EKRAN_KODU = v.EKRAN_KODU);

-- Varsayılan yetkiler (Şef her ekrana her zaman erişir; bu tablo diğer roller içindir)
INSERT INTO ROL_EKRAN_YETKI (ROL_ID, EKRAN_ID)
SELECT r.ROL_ID, e.EKRAN_ID
FROM EKRANLAR e
CROSS JOIN ROLLER r
WHERE (   (r.ROL_ID = 1 AND e.EKRAN_KODU IN (N'ANASAYFA',N'OZET',N'ARIZA_BILDIR',N'TALEPLERIM',N'ARIZA_DETAY',N'BILDIRIMLER',N'PROFIL'))
       OR (r.ROL_ID = 2 AND e.EKRAN_KODU IN (N'ANASAYFA',N'OZET',N'ARIZA_BILDIR',N'TALEPLERIM',N'GELEN_ARIZALAR',N'ISLERIM',N'ARIZA_DETAY',N'BILDIRIMLER',N'PROFIL'))
       OR (r.ROL_ID = 3)
       OR (r.ROL_ID = 4 AND e.EKRAN_KODU IN (N'ANASAYFA',N'OZET',N'DANISMAN_ISLERIM',N'ARIZA_DETAY',N'BILDIRIMLER',N'PROFIL')))
  AND NOT EXISTS (SELECT 1 FROM ROL_EKRAN_YETKI y WHERE y.ROL_ID = r.ROL_ID AND y.EKRAN_ID = e.EKRAN_ID);

-- İlk yönetici hesabı (Bakım Onarım Şefi)
--   Kullanıcı adı : admin
--   Şifre         : Erva123.   (sonundaki nokta şifreye dahildir)
INSERT INTO KULLANICI (KULLANICI_ADI, SIFRE_HASH, ADI, SOYADI, ROL_ID, SIFRE_DEGISMELI)
SELECT N'admin', N'PBKDF2-SHA256$100000$VQnVCT3xGYkh+TXGORgDxA==$eJcTM5rW6COW+mwT+1hnthoOmIx74xK67DTN7a4//mo=', N'Bakım Onarım', N'Şefi', 3, 0
WHERE NOT EXISTS (SELECT 1 FROM KULLANICI WHERE KULLANICI_ADI = N'admin');
GO
