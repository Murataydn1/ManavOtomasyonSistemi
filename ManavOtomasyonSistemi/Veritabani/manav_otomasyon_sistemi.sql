-- =====================================================================
--  MANAV OTOMASYON SİSTEMİ - VERİTABANI (kurulum + güncelleme, tek dosya)
-- ---------------------------------------------------------------------
--  * Boş bir sunucuda: veritabanını, tabloları ve başlangıç verilerini kurar.
--  * Eski bir veritabanında: eksik sütunları ekler, şifreleri tek sütuna
--    taşır. Mevcut verileri SİLMEZ.
--  Birden fazla kez çalıştırmak güvenlidir. MySQL 5.7/8.x ve MariaDB'de
--  çalışır (phpMyAdmin > İçe Aktar ile de yüklenebilir).
-- =====================================================================

SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS manav_otomasyon_sistemi
    CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;
USE manav_otomasyon_sistemi;

-- =====================================================================
--  1) TABLOLAR (yoksa oluşturulur, varsa dokunulmaz)
-- =====================================================================

-- Kullanıcılar (şifre PBKDF2-SHA256 hash'i olarak, tek sütunda "tuz:hash")
CREATE TABLE IF NOT EXISTS kullanicilar (
    kullanici_id   INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    kullanici_adi  VARCHAR(50)  NOT NULL UNIQUE,
    ad_soyad       VARCHAR(100) NOT NULL,
    sifre_hash     VARCHAR(128) NOT NULL,
    rol            VARCHAR(20)  NOT NULL DEFAULT 'Kasiyer',
    aktif          TINYINT(1)   NOT NULL DEFAULT 1,
    son_giris      DATETIME     NULL
) ENGINE=InnoDB;

-- Kategoriler
CREATE TABLE IF NOT EXISTS kategoriler (
    kategori_id   INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    kategori_adi  VARCHAR(50)  NOT NULL UNIQUE
) ENGINE=InnoDB;

-- Ürünler (birim: kg / adet / demet)
CREATE TABLE IF NOT EXISTS urunler (
    urun_id       INT UNSIGNED  NOT NULL AUTO_INCREMENT PRIMARY KEY,
    urun_adi      VARCHAR(100)  NOT NULL UNIQUE,
    kategori_id   INT UNSIGNED  NOT NULL,
    birim         VARCHAR(10)   NOT NULL DEFAULT 'kg',
    alis_fiyati   DECIMAL(10,2) NOT NULL DEFAULT 0,
    satis_fiyati  DECIMAL(10,2) NOT NULL DEFAULT 0,
    stok          DECIMAL(10,3) NOT NULL DEFAULT 0,
    gorsel        VARCHAR(255)  NULL,   -- Gorseller klasöründeki dosya adı
    FOREIGN KEY (kategori_id) REFERENCES kategoriler (kategori_id)
) ENGINE=InnoDB;

-- Satışlar (fiş)
--   alinan_tutar / para_ustu yalnızca nakit satışta dolar; kartta NULL kalır.
CREATE TABLE IF NOT EXISTS satislar (
    satis_id      INT UNSIGNED  NOT NULL AUTO_INCREMENT PRIMARY KEY,
    kullanici_id  INT UNSIGNED  NULL,
    satis_tarihi  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    odeme_turu    VARCHAR(20)   NOT NULL DEFAULT 'Nakit',
    toplam_tutar  DECIMAL(12,2) NOT NULL DEFAULT 0,
    alinan_tutar  DECIMAL(12,2) NULL,
    para_ustu     DECIMAL(12,2) NULL,
    FOREIGN KEY (kullanici_id) REFERENCES kullanicilar (kullanici_id) ON DELETE SET NULL
) ENGINE=InnoDB;

-- Satış kalemleri
CREATE TABLE IF NOT EXISTS satis_detaylari (
    satis_detay_id  INT UNSIGNED  NOT NULL AUTO_INCREMENT PRIMARY KEY,
    satis_id        INT UNSIGNED  NOT NULL,
    urun_id         INT UNSIGNED  NOT NULL,
    miktar          DECIMAL(10,3) NOT NULL,
    birim_fiyat     DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (satis_id) REFERENCES satislar (satis_id) ON DELETE CASCADE,
    FOREIGN KEY (urun_id)  REFERENCES urunler (urun_id)
) ENGINE=InnoDB;

-- =====================================================================
--  2) ESKİ VERİTABANLARI İÇİN GÜNCELLEMELER
--     (yeni kurulumda hiçbiri bir şey yapmaz)
-- =====================================================================

-- 2a) kullanicilar.rol yoksa ekle (Yönetici / Kasiyer / Personel)
SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'kullanicilar'
               AND COLUMN_NAME = 'rol');
SET @sql := IF(@var = 0,
    'ALTER TABLE kullanicilar ADD COLUMN rol VARCHAR(20) NOT NULL DEFAULT ''Kasiyer''',
    'DO 0');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- 2b) kullanicilar.aktif yoksa ekle (1 = aktif, 0 = pasif)
SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'kullanicilar'
               AND COLUMN_NAME = 'aktif');
SET @sql := IF(@var = 0,
    'ALTER TABLE kullanicilar ADD COLUMN aktif TINYINT(1) NOT NULL DEFAULT 1',
    'DO 0');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- 2c) Şifreler tek sütunda: sifre_tuz varsa "tuz:hash" olarak sifre_hash'e
--     taşı ve sifre_tuz'u kaldır. Şifreler DEĞİŞMEZ.
SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'kullanicilar'
               AND COLUMN_NAME = 'sifre_tuz');
SET @sql := IF(@var = 1,
    'UPDATE kullanicilar SET sifre_hash = CONCAT(sifre_tuz, '':'', sifre_hash) WHERE sifre_hash NOT LIKE ''%:%''',
    'DO 0');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;
SET @sql := IF(@var = 1, 'ALTER TABLE kullanicilar DROP COLUMN sifre_tuz', 'DO 0');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- 2d) urunler.gorsel yoksa ekle
SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'urunler'
               AND COLUMN_NAME = 'gorsel');
SET @sql := IF(@var = 0,
    'ALTER TABLE urunler ADD COLUMN gorsel VARCHAR(255) NULL AFTER stok',
    'DO 0');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- 2e) satislar.alinan_tutar yoksa ekle
SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'satislar'
               AND COLUMN_NAME = 'alinan_tutar');
SET @sql := IF(@var = 0,
    'ALTER TABLE satislar ADD COLUMN alinan_tutar DECIMAL(12,2) NULL AFTER toplam_tutar',
    'DO 0');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- 2f) satislar.para_ustu yoksa ekle
SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'satislar'
               AND COLUMN_NAME = 'para_ustu');
SET @sql := IF(@var = 0,
    'ALTER TABLE satislar ADD COLUMN para_ustu DECIMAL(12,2) NULL AFTER alinan_tutar',
    'DO 0');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- 2g) Rol yazımını tek biçime getir ('Yonetici' -> 'Yönetici')
UPDATE kullanicilar SET rol = 'Yönetici' WHERE rol = 'Yonetici';

-- =====================================================================
--  3) BAŞLANGIÇ VERİLERİ (yalnızca tablo boşsa eklenir)
-- =====================================================================

--  Yalnızca tablo BOŞKEN eklenir: kurulu bir veritabanında silinen kayıtlar
--  bir sonraki açılışta geri gelmez.

-- Kullanıcılar: murat (Yönetici), mehmet (Kasiyer)
INSERT INTO kullanicilar (kullanici_adi, ad_soyad, sifre_hash, rol)
SELECT v.ad, v.ad_soyad, v.hash, v.rol FROM (
    SELECT 'murat'  AS ad, 'Murat'  AS ad_soyad,
           'pSPsQvcWThUfm2JtdgAOHQ==:ySL7hArlj9sBOya7zWtbuznVbMpV7yS4SQB3OSS+ir4=' AS hash,
           'Yönetici' AS rol
    UNION ALL
    SELECT 'mehmet', 'Mehmet',
           'bvhX0jkXNidUFPGzholAjA==:uJG5NDqfclOQFInCuFsaulvCCnqsPi4NNyCoRUUgnCY=',
           'Kasiyer'
) v
 WHERE NOT EXISTS (SELECT 1 FROM kullanicilar);

-- Kategoriler
INSERT INTO kategoriler (kategori_adi)
SELECT k.ad FROM (SELECT 'Meyve' AS ad UNION ALL SELECT 'Sebze' UNION ALL SELECT 'Yeşillik') k
 WHERE NOT EXISTS (SELECT 1 FROM kategoriler);

-- Ürünler (kategori adıyla eşlenir; görseller programın içinden
-- Gorseller klasörüne açılışta kopyalanır)
INSERT INTO urunler (urun_adi, kategori_id, birim, alis_fiyati, satis_fiyati, stok, gorsel)
SELECT v.ad, k.kategori_id, v.birim, v.alis, v.satis, v.stok, v.gorsel FROM (
              SELECT 'Armut' AS ad, 'Meyve' AS kategori, 'kg' AS birim, 55.00 AS alis, 65.00 AS satis, 200.000 AS stok, '3155514aa513467296ab591426a479a5.png' AS gorsel
    UNION ALL SELECT 'Muz',      'Meyve',    'kg',   50.00, 90.00, 200.000, '087dea7f873d468f887eca8e5ad1a832.png'
    UNION ALL SELECT 'Elma',     'Meyve',    'kg',   50.00, 90.00, 200.000, '3168420af73f4b37a525ac586ba66112.png'
    UNION ALL SELECT 'Portakal', 'Meyve',    'kg',   50.00, 80.00, 200.000, '6000f1622b35463daf8eaa8fa9486d4a.png'
    UNION ALL SELECT 'Çilek',    'Meyve',    'kg',   40.00, 80.00, 150.000, 'a44f9d24a4434bdfba296be34bb41ac7.png'
    UNION ALL SELECT 'Patates',  'Sebze',    'kg',   20.00, 30.00, 200.000, 'b56f283745ea42cba9e71eb8842b35ab.png'
    UNION ALL SELECT 'Maydanoz', 'Yeşillik', 'adet',  5.00, 10.00, 100.000, 'cda327b2d39b42bc9981e4efeb7ca300.png'
) v
INNER JOIN kategoriler k ON k.kategori_adi = v.kategori
 WHERE NOT EXISTS (SELECT 1 FROM urunler);

-- Hiç yönetici yoksa (ör. rol sütunu yeni eklendiyse herkes 'Kasiyer' olur)
-- ilk kullanıcıyı yönetici ve aktif yap; aksi halde kimse kullanıcı
-- yönetimi ekranına giremez.
SET @yoneticiSayisi := (SELECT COUNT(*) FROM kullanicilar WHERE rol = 'Yönetici');
SET @ilkKullanici   := (SELECT MIN(kullanici_id) FROM kullanicilar);
UPDATE kullanicilar
   SET rol = 'Yönetici', aktif = 1
 WHERE @yoneticiSayisi = 0 AND kullanici_id = @ilkKullanici;
