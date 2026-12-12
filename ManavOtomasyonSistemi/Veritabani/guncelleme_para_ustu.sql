-- =====================================================================
--  MANAV OTOMASYON - GÜNCELLEME: nakit satışta alınan tutar ve para üstü
-- ---------------------------------------------------------------------
--  Mevcut verileri SİLMEZ. Birden fazla kez çalıştırmak güvenlidir:
--  sütun zaten varsa dokunmaz. MySQL 5.7/8.x ve MariaDB'de çalışır.
--  Eski satışlarda ve kartlı satışlarda iki sütun da NULL kalır.
-- =====================================================================

SET NAMES utf8mb4;
USE manav_otomasyon;

-- 1) alinan_tutar sütunu yoksa ekle
SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE()
               AND TABLE_NAME   = 'satislar'
               AND COLUMN_NAME  = 'alinan_tutar');
SET @sql := IF(@var = 0,
    'ALTER TABLE satislar ADD COLUMN alinan_tutar DECIMAL(12,2) NULL AFTER toplam_tutar',
    'SELECT ''alinan_tutar sütunu zaten var'' AS bilgi');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- 2) para_ustu sütunu yoksa ekle
SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE()
               AND TABLE_NAME   = 'satislar'
               AND COLUMN_NAME  = 'para_ustu');
SET @sql := IF(@var = 0,
    'ALTER TABLE satislar ADD COLUMN para_ustu DECIMAL(12,2) NULL AFTER alinan_tutar',
    'SELECT ''para_ustu sütunu zaten var'' AS bilgi');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- Kontrol
SHOW COLUMNS FROM satislar;
