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

INSERT INTO kullanicilar (kullanici_adi, ad_soyad, sifre_hash, rol)
SELECT 'murat', 'Murat',
       'pSPsQvcWThUfm2JtdgAOHQ==:ySL7hArlj9sBOya7zWtbuznVbMpV7yS4SQB3OSS+ir4=',
       'Yönetici'
  FROM DUAL
 WHERE NOT EXISTS (SELECT 1 FROM kullanicilar);

INSERT INTO kategoriler (kategori_adi)
SELECT k.ad FROM (SELECT 'Meyve' AS ad UNION ALL SELECT 'Sebze' UNION ALL SELECT 'Yeşillik') k
 WHERE NOT EXISTS (SELECT 1 FROM kategoriler);

-- Hiç yönetici yoksa (ör. rol sütunu yeni eklendiyse herkes 'Kasiyer' olur)
-- ilk kullanıcıyı yönetici ve aktif yap; aksi halde kimse kullanıcı
-- yönetimi ekranına giremez.
SET @yoneticiSayisi := (SELECT COUNT(*) FROM kullanicilar WHERE rol = 'Yönetici');
SET @ilkKullanici   := (SELECT MIN(kullanici_id) FROM kullanicilar);
UPDATE kullanicilar
   SET rol = 'Yönetici', aktif = 1
 WHERE @yoneticiSayisi = 0 AND kullanici_id = @ilkKullanici;
