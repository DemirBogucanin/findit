-- Kreiranje baze podataka
CREATE DATABASE IF NOT EXISTS findit_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE findit_db;

-- Tabela korisnika
CREATE TABLE IF NOT EXISTS korisnici (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ime VARCHAR(50) NOT NULL,
    prezime VARCHAR(50) NOT NULL,
    email VARCHAR(100) NOT NULL UNIQUE,
    lozinka VARCHAR(255) NOT NULL,
    datum_registracije TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Tabela predmeta (prijava izgubljenih i pronađenih stvari)
CREATE TABLE IF NOT EXISTS predmeti (
    id INT AUTO_INCREMENT PRIMARY KEY,
    korisnik_id INT NOT NULL,
    tip ENUM('izgubljeno', 'pronadjeno') NOT NULL,
    naziv VARCHAR(100) NOT NULL,
    kategorija VARCHAR(50) NOT NULL,
    lokacija VARCHAR(100) NOT NULL,
    datum DATE NOT NULL,
    opis TEXT,
    status ENUM('aktivan', 'pronadjen', 'vracen') DEFAULT 'aktivan',
    datum_kreiranja TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (korisnik_id) REFERENCES korisnici(id) ON DELETE CASCADE
);

-- Dodavanje testnog korisnika (lozinka: 123456)
INSERT INTO korisnici (ime, prezime, email, lozinka) 
VALUES ('Marko', 'Marković', 'marko@example.com', '123456')
ON DUPLICATE KEY UPDATE email=email;
