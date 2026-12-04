-- =====================================================================
--  MANAV OTOMASYON - GÜNCELLEME: rol ve aktif sütunları
-- ---------------------------------------------------------------------
--  Mevcut verileri SİLMEZ. Birden fazla kez çalıştırmak güvenlidir:
--  sütun zaten varsa dokunmaz. MySQL 5.7/8.x ve MariaDB'de çalışır.
-- =====================================================================

SET NAMES utf8mb4;
USE manav_otomasyon;

-- 1) rol sütunu yoksa ekle (Yönetici / Kasiyer / Personel)
SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE()
               AND TABLE_NAME   = 'kullanicilar'
               AND COLUMN_NAME  = 'rol');
SET @sql := IF(@var = 0,
    'ALTER TABLE kullanicilar ADD COLUMN rol VARCHAR(20) NOT NULL DEFAULT ''Kasiyer''',
    'SELECT ''rol sütunu zaten var'' AS bilgi');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- 2) aktif sütunu yoksa ekle (1 = aktif, 0 = pasif)
SET @var := (SELECT COUNT(*) FROM information_schema.COLUMNS
             WHERE TABLE_SCHEMA = DATABASE()
               AND TABLE_NAME   = 'kullanicilar'
               AND COLUMN_NAME  = 'aktif');
SET @sql := IF(@var = 0,
    'ALTER TABLE kullanicilar ADD COLUMN aktif TINYINT(1) NOT NULL DEFAULT 1',
    'SELECT ''aktif sütunu zaten var'' AS bilgi');
PREPARE komut FROM @sql; EXECUTE komut; DEALLOCATE PREPARE komut;

-- 3) Rol yazımını tek biçime getir ('Yonetici' -> 'Yönetici')
UPDATE kullanicilar SET rol = 'Yönetici' WHERE rol = 'Yonetici';

-- 4) Hiç yönetici yoksa (rol sütunu yeni eklendiyse herkes 'Kasiyer' olur)
--    ilk kaydedilen kullanıcıyı yönetici ve aktif yap; aksi halde kimse
--    kullanıcı yönetimi ekranına giremez.
SET @yoneticiSayisi := (SELECT COUNT(*) FROM kullanicilar WHERE rol = 'Yönetici');
SET @ilkKullanici   := (SELECT MIN(kullanici_id) FROM kullanicilar);
UPDATE kullanicilar
   SET rol = 'Yönetici', aktif = 1
 WHERE @yoneticiSayisi = 0 AND kullanici_id = @ilkKullanici;

-- Kontrol
SELECT kullanici_id, kullanici_adi, ad_soyad, rol, aktif FROM kullanicilar;
