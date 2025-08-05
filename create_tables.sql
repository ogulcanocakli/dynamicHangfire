-- Jobs tablosu için manual SQL script
USE hangfire;

CREATE TABLE IF NOT EXISTS `Jobs` (
    `Id` varchar(50) NOT NULL,
    `Name` varchar(200) NOT NULL,
    `Type` varchar(100) NOT NULL,
    `Parameters` longtext NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `ScheduledAt` datetime(6) NULL,
    `CronExpression` varchar(100) NULL,
    `Status` varchar(50) NOT NULL,
    `Result` longtext NULL,
    `ErrorMessage` longtext NULL,
    PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- EF Migration history tablosu
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- İlk migration kaydını ekle
INSERT IGNORE INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) 
VALUES ('20250801_InitialCreate', '8.0.11');
