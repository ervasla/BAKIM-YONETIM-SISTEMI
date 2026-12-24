-- =====================================================================
--  ÖRNEK (DEMO) VERİLER - isteğe bağlıdır (SQL Server)
-- =====================================================================
--  veritabani_kurulum.sql çalıştırıldıktan SONRA çalıştırılır.
--  Tanıtım ve test için örnek birim, ekipman, arıza kodu ve her rolden
--  birer kullanıcı ekler. Gerçek kullanıma geçmeden önce demo kullanıcıları
--  Kullanıcılar ekranından pasife alın.
--
--  Demo kullanıcıların şifresi: Bakim.2026
--    personel1  -> Personel
--    bakim1     -> Bakım Onarım Personeli
--    bakim2     -> Bakım Onarım Personeli
--    danisman1  -> Dış Danışman
-- =====================================================================
USE bakim_yonetim_web;
GO

IF NOT EXISTS (SELECT 1 FROM BIRIMLER)
    INSERT INTO BIRIMLER (Birim_adi) VALUES
     (N'Üretim'), (N'Bakım Onarım'), (N'Elektrik'), (N'Bilgi İşlem'), (N'Kalite Kontrol'), (N'İdari İşler');

IF NOT EXISTS (SELECT 1 FROM ARIZA_KODLARI)
    INSERT INTO ARIZA_KODLARI (Ariza_kodu, Ariza_adi) VALUES
     (N'MEK-01', N'Mekanik Arıza'),
     (N'ELK-01', N'Elektrik Arızası'),
     (N'HID-01', N'Hidrolik Kaçak'),
     (N'PNM-01', N'Pnömatik Arıza'),
     (N'OTM-01', N'Otomasyon / PLC Hatası'),
     (N'YAZ-01', N'Yazılım Hatası'),
     (N'BIN-01', N'Bina / Tesisat Arızası');

IF NOT EXISTS (SELECT 1 FROM EKIPMANLAR)
    INSERT INTO EKIPMANLAR (Ekipman_kodu, Ekipman_adi, Birim_id, Konum)
    SELECT v.KOD, v.AD, (SELECT MIN(B.Birim_id) FROM BIRIMLER B WHERE B.Birim_adi = v.BIRIM), v.KONUM
    FROM (VALUES
     (N'PRS-001', N'Hidrolik Pres',   N'Üretim',       N'A Blok - Hat 1'),
     (N'CNC-002', N'CNC Tezgahı',     N'Üretim',       N'A Blok - Hat 2'),
     (N'KMP-003', N'Hava Kompresörü', N'Bakım Onarım', N'Kompresör Odası'),
     (N'KNV-004', N'Konveyör Bant',   N'Üretim',       N'B Blok - Sevkiyat'),
     (N'TRF-005', N'Dağıtım Trafosu',           N'Elektrik',       N'Trafo Merkezi'),
     (N'JEN-006', N'Jeneratör',                 N'Elektrik',       N'Enerji Binası'),
     (N'SRV-001', N'Sunucu ve Ağ Switch',           N'Bilgi İşlem',    N'Sistem Odası'),
     (N'YAZ-002', N'Ana Ağ Yazıcısı',               N'Bilgi İşlem',    N'Ortak Ofis Alanı'),
     (N'KMR-003', N'Güvenlik Kamera Sistemi',       N'Bilgi İşlem',    N'Danışma / Bina Çevresi'),
     (N'YAZ-001', N'Kurumsal Yazılım / ERP / Ağ',   N'Bilgi İşlem',    N'Genel Ağ / Sunucu'),
     (N'AYD-001', N'Ofis Aydınlatma / Priz Hattı',  N'Bilgi İşlem',    N'Bilgi İşlem Ofisi'),
     (N'OLC-001', N'Ölçüm / Test Cihazı',           N'Kalite Kontrol', N'Kalite Laboratuvarı'),
     (N'KLM-001', N'Laboratuvar Kliması',           N'Kalite Kontrol', N'Kalite Laboratuvarı'),
     (N'AYD-002', N'Laboratuvar Aydınlatma Sistemi',N'Kalite Kontrol', N'Kalite Laboratuvarı'),
     (N'TES-001', N'Laboratuvar Su / Tesisat Hattı',N'Kalite Kontrol', N'Kalite Laboratuvarı'),
     (N'KLM-002', N'Kat İklimlendirme Kliması',     N'İdari İşler',    N'İdari Kat'),
     (N'TRN-001', N'Turnike / Giriş Sistemi',       N'İdari İşler',    N'Ana Giriş'),
     (N'AYD-003', N'Bina Aydınlatma Sistemi',       N'İdari İşler',    N'İdari Kat'),
     (N'TES-002', N'Bina Su / Sıhhi Tesisat',       N'İdari İşler',    N'İdari Kat')
    ) v (KOD, AD, BIRIM, KONUM);

IF NOT EXISTS (SELECT 1 FROM KULLANICI WHERE KULLANICI_ADI = N'personel1')
    INSERT INTO KULLANICI (KULLANICI_ADI, SIFRE_HASH, ADI, SOYADI, ROL_ID, BIRIM_ID, FIRMA_ADI, UZMANLIK, SIFRE_DEGISMELI)
    SELECT v.KADI, v.HASH, v.ADI, v.SOYADI, v.ROL, (SELECT MIN(B.Birim_id) FROM BIRIMLER B WHERE B.Birim_adi = v.BIRIM), v.FIRMA, v.UZMANLIK, 0
    FROM (VALUES
     (N'personel1', N'PBKDF2-SHA256$100000$VVHZrOos1ec2C1rDWsEB+A==$GrU2GLQksWz3ZJDemtdMTaI+A+F5HUPensKXVnNWP3I=', N'Ayşe',   N'Yılmaz', 1, N'Üretim',       NULL, NULL),
     (N'bakim1',    N'PBKDF2-SHA256$100000$VVHZrOos1ec2C1rDWsEB+A==$GrU2GLQksWz3ZJDemtdMTaI+A+F5HUPensKXVnNWP3I=', N'Mehmet', N'Demir',  2, N'Bakım Onarım', NULL, NULL),
     (N'bakim2',    N'PBKDF2-SHA256$100000$VVHZrOos1ec2C1rDWsEB+A==$GrU2GLQksWz3ZJDemtdMTaI+A+F5HUPensKXVnNWP3I=', N'Ali',    N'Kaya',   2, N'Elektrik',     NULL, NULL),
     (N'danisman1', N'PBKDF2-SHA256$100000$VVHZrOos1ec2C1rDWsEB+A==$GrU2GLQksWz3ZJDemtdMTaI+A+F5HUPensKXVnNWP3I=', N'Can',    N'Öztürk', 4, NULL,
        N'Öztürk Endüstriyel Servis', N'Hidrolik ve pnömatik sistemler')
    ) v (KADI, HASH, ADI, SOYADI, ROL, BIRIM, FIRMA, UZMANLIK);
GO
