-- =====================================================================
--  MANAV OTOMASYON - GÜNCELLEME: ürün görseli
-- ---------------------------------------------------------------------
--  Mevcut verileri SİLMEZ. Birden fazla kez çalıştırmak güvenlidir:
--  sütun zaten varsa dokunmaz. MySQL 5.7/8.x ve MariaDB'de çalışır.
--  Görselin kendisi veritabanında değil, uygulamanın Gorseller klasöründe
--  durur; bu sütunda yalnızca dosya adı tutulur (görseli olmayan ürünlerde NULL).
-- =====================================================================

SET NAMES utf8mb4;
USE manav_otomasyon;

SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE()
               AND TABLE_NAME   = 'urunler'
               AND COLUMN_NAME  = 'gorsel');
SET @sql := IF(@var = 0,
    'ALTER TABLE urunler ADD COLUMN gorsel VARCHAR(255) NULL AFTER stok',
    'SELECT ''gorsel sütunu zaten var'' AS bilgi');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- Kontrol
SHOW COLUMNS FROM urunler;
