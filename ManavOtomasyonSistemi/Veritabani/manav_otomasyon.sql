-- =====================================================================
--  MANAV OTOMASYON SİSTEMİ - VERİTABANI
-- ---------------------------------------------------------------------
--  phpMyAdmin > İçe Aktar > bu dosyayı seç > İçe Aktar
--  (Veritabanı yoksa oluşturulur. Bu 5 tablo varsa silinip yeniden
--   kurulur; içindeki veriler gider.)
--
--  Varsayılan giriş:  kullanıcı adı: murat   şifre: 123456
-- =====================================================================

SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS manav_otomasyon
    CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;
USE manav_otomasyon;

SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS satis_detaylari;
DROP TABLE IF EXISTS satislar;
DROP TABLE IF EXISTS urunler;
DROP TABLE IF EXISTS kategoriler;
DROP TABLE IF EXISTS kullanicilar;
SET FOREIGN_KEY_CHECKS = 1;

-- 1. Kullanıcılar (şifre PBKDF2-SHA256 hash'i olarak saklanır)
CREATE TABLE kullanicilar (
    kullanici_id   INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    kullanici_adi  VARCHAR(50)  NOT NULL UNIQUE,
    ad_soyad       VARCHAR(100) NOT NULL,
    sifre_tuz      VARCHAR(64)  NOT NULL,
    sifre_hash     VARCHAR(128) NOT NULL,
    rol            VARCHAR(20)  NOT NULL DEFAULT 'Kasiyer',
    aktif          TINYINT(1)   NOT NULL DEFAULT 1,
    son_giris      DATETIME     NULL
) ENGINE=InnoDB;

-- 2. Kategoriler
CREATE TABLE kategoriler (
    kategori_id   INT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,
    kategori_adi  VARCHAR(50)  NOT NULL UNIQUE
) ENGINE=InnoDB;

-- 3. Ürünler (birim: kg / adet / demet)
CREATE TABLE urunler (
    urun_id       INT UNSIGNED  NOT NULL AUTO_INCREMENT PRIMARY KEY,
    urun_adi      VARCHAR(100)  NOT NULL UNIQUE,
    kategori_id   INT UNSIGNED  NOT NULL,
    birim         VARCHAR(10)   NOT NULL DEFAULT 'kg',
    alis_fiyati   DECIMAL(10,2) NOT NULL DEFAULT 0,
    satis_fiyati  DECIMAL(10,2) NOT NULL DEFAULT 0,
    stok          DECIMAL(10,3) NOT NULL DEFAULT 0,
    FOREIGN KEY (kategori_id) REFERENCES kategoriler (kategori_id)
) ENGINE=InnoDB;

-- 4. Satışlar (fiş)
CREATE TABLE satislar (
    satis_id      INT UNSIGNED  NOT NULL AUTO_INCREMENT PRIMARY KEY,
    kullanici_id  INT UNSIGNED  NULL,
    satis_tarihi  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    odeme_turu    VARCHAR(20)   NOT NULL DEFAULT 'Nakit',
    toplam_tutar  DECIMAL(12,2) NOT NULL DEFAULT 0,
    FOREIGN KEY (kullanici_id) REFERENCES kullanicilar (kullanici_id) ON DELETE SET NULL
) ENGINE=InnoDB;

-- 5. Satış kalemleri
CREATE TABLE satis_detaylari (
    satis_detay_id  INT UNSIGNED  NOT NULL AUTO_INCREMENT PRIMARY KEY,
    satis_id        INT UNSIGNED  NOT NULL,
    urun_id         INT UNSIGNED  NOT NULL,
    miktar          DECIMAL(10,3) NOT NULL,
    birim_fiyat     DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (satis_id) REFERENCES satislar (satis_id) ON DELETE CASCADE,
    FOREIGN KEY (urun_id)  REFERENCES urunler (urun_id)
) ENGINE=InnoDB;

-- Başlangıç verileri
INSERT INTO kullanicilar (kullanici_adi, ad_soyad, sifre_tuz, sifre_hash, rol) VALUES
('murat', 'Murat',
 'pSPsQvcWThUfm2JtdgAOHQ==',
 'ySL7hArlj9sBOya7zWtbuznVbMpV7yS4SQB3OSS+ir4=',
 'Yönetici');

INSERT INTO kategoriler (kategori_adi) VALUES
('Meyve'), ('Sebze'), ('Yeşillik');
