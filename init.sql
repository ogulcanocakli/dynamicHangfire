-- MySQL init script for Hangfire database
CREATE DATABASE IF NOT EXISTS hangfire CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE hangfire;

-- Hangfire tabloları kurulum sırasında otomatik oluşturulacak
-- Bu script sadece veritabanını hazırlar
