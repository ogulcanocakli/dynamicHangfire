-- Migration history'yi temizle ve Jobs tablosunu sil (eğer varsa)
USE hangfire;

-- Önce migration history'yi temizle
DELETE FROM __EFMigrationsHistory WHERE MigrationId = '20250806133319_Initial';

-- Jobs tablosunu sil (eğer varsa)
DROP TABLE IF EXISTS Jobs;

-- Migration'ı yeniden çalıştırmaya hazırla
SELECT 'Migration history temizlendi ve Jobs tablosu silindi' as Message;
