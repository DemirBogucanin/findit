-- FindIt - Korak 1: baza findit_db i tabela items
-- Pokrenuti u MySQL-u (npr. MySQL Workbench ili komandna linija):
--   mysql -u root -p < items_skripta.sql

CREATE DATABASE IF NOT EXISTS findit_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE findit_db;

CREATE TABLE IF NOT EXISTS items (
    id           INT           NOT NULL AUTO_INCREMENT,
    title        VARCHAR(200)  NOT NULL,
    description  TEXT          NULL,
    category     VARCHAR(100)  NULL,
    location     VARCHAR(200)  NULL,
    status       ENUM('Izgubljeno', 'Nađeno', 'Vraćeno') NOT NULL DEFAULT 'Izgubljeno',
    date_logged  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    contact_info VARCHAR(255)  NULL,
    PRIMARY KEY (id),
    INDEX idx_items_status (status),
    INDEX idx_items_category (category),
    INDEX idx_items_date_logged (date_logged)
) ENGINE = InnoDB
  DEFAULT CHARACTER SET = utf8mb4
  COLLATE = utf8mb4_unicode_ci;
