-- =====================================================================
--  FindIt - relacija MySQL baza podataka (Koraci 1-6)
--  Predmet: Poslovni informacioni sistemi
--  DBMS:    MySQL / MariaDB (XAMPP, phpMyAdmin)
--  Verzija: 2.0
--
--  Sadržaj:
--    1. Kreiranje baze findit_db (utf8mb4)
--    2. Tabele: korisnici, kategorije, lokacije, predmeti, poklapanja
--    3. Primarni i strani ključevi, indeksi, CHECK ograničenja
--    4. Testni podaci za demonstraciju (uključujući parove za uparivanje)
--
--  NAPOMENA:
--    Skripta je idempotentna - može se ponovo importovati.
--    Ponovni import BRIŠE postojeće FindIt tabele i testne podatke!
--    Pre importa na postojeću bazu napravite backup.
--
--  Testni nalozi (lozinka se čuva kao SHA-256 hash):
--    admin@findit.rs           / admin123      (uloga: Admin)
--    amar@student.rs           / korisnik123   (uloga: Korisnik)
--    lejla@student.rs          / korisnik123   (uloga: Korisnik)
--    furkan.bejtovic@student.rs / korisnik123  (uloga: Korisnik)
--    belma.mahmutovic@student.rs / korisnik123 (uloga: Korisnik)
--    emin.sulejmanovic@student.rs / korisnik123 (uloga: Korisnik)
--    almasa.bogucanin@student.rs / korisnik123 (uloga: Korisnik)
--    bekim.plojevic@student.rs / korisnik123   (uloga: Korisnik)
-- =====================================================================

SET NAMES utf8mb4;
SET time_zone = '+01:00';

CREATE DATABASE IF NOT EXISTS findit_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE findit_db;

-- ---------------------------------------------------------------------
-- 0. Čišćenje postojećih tabela (i starijih verzija šeme)
-- ---------------------------------------------------------------------
SET FOREIGN_KEY_CHECKS = 0;

DROP TABLE IF EXISTS poklapanja;
DROP TABLE IF EXISTS predmeti;
DROP TABLE IF EXISTS lokacije;
DROP TABLE IF EXISTS kategorije;
DROP TABLE IF EXISTS korisnici;

-- Starije (singularne) tabele iz ranijih pokušaja - uklanjaju se radi čistog stanja.
DROP TABLE IF EXISTS poklapanje;
DROP TABLE IF EXISTS prijava;
DROP TABLE IF EXISTS lokacija;
DROP TABLE IF EXISTS kategorija;
DROP TABLE IF EXISTS korisnik;
DROP TABLE IF EXISTS items;

SET FOREIGN_KEY_CHECKS = 1;

-- ---------------------------------------------------------------------
-- 1. KORISNICI
--    Uloge: Admin (administracija) i Korisnik (student/osoba).
--    Lozinka se čuva isključivo kao SHA-256 hash (64 hex znaka),
--    nikada kao običan tekst.
-- ---------------------------------------------------------------------
CREATE TABLE korisnici (
    korisnik_id         INT             NOT NULL AUTO_INCREMENT,
    ime                 VARCHAR(50)     NOT NULL,
    prezime             VARCHAR(50)     NOT NULL,
    email               VARCHAR(100)    NOT NULL,
    lozinka_hash        CHAR(64)        NOT NULL,
    telefon             VARCHAR(20)     NULL,
    uloga               ENUM('Admin', 'Korisnik') NOT NULL DEFAULT 'Korisnik',
    datum_registracije  DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (korisnik_id),
    UNIQUE KEY uq_korisnici_email (email),
    KEY idx_korisnici_uloga (uloga)
) ENGINE = InnoDB
  DEFAULT CHARACTER SET = utf8mb4
  COLLATE = utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- 2. KATEGORIJE
--    Šifrarnik kategorija predmeta (Telefoni, Novčanici, Ključevi...).
-- ---------------------------------------------------------------------
CREATE TABLE kategorije (
    kategorija_id   INT             NOT NULL AUTO_INCREMENT,
    naziv           VARCHAR(100)    NOT NULL,
    opis            VARCHAR(255)    NULL,
    PRIMARY KEY (kategorija_id),
    UNIQUE KEY uq_kategorije_naziv (naziv)
) ENGINE = InnoDB
  DEFAULT CHARACTER SET = utf8mb4
  COLLATE = utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- 3. LOKACIJE
--    Šifrarnik lokacija na fakultetu (Amfiteatar A, Biblioteka...).
-- ---------------------------------------------------------------------
CREATE TABLE lokacije (
    lokacija_id     INT             NOT NULL AUTO_INCREMENT,
    naziv           VARCHAR(100)    NOT NULL,
    opis            VARCHAR(255)    NULL,
    PRIMARY KEY (lokacija_id),
    UNIQUE KEY uq_lokacije_naziv (naziv)
) ENGINE = InnoDB
  DEFAULT CHARACTER SET = utf8mb4
  COLLATE = utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- 4. PREDMETI (prijave izgubljenih i pronađenih stvari)
--    tip:    Izgubljeno | Nađeno
--    status: Aktivan | Pronađen | Vraćen
--    FULLTEXT indeks služi za pretragu po ključnim rečima
--    i za algoritam automatskog uparivanja (Korak 5).
-- ---------------------------------------------------------------------
CREATE TABLE predmeti (
    predmet_id          INT             NOT NULL AUTO_INCREMENT,
    korisnik_id         INT             NOT NULL,
    kategorija_id       INT             NOT NULL,
    lokacija_id         INT             NOT NULL,
    tip                 ENUM('Izgubljeno', 'Nađeno') NOT NULL,
    naziv               VARCHAR(150)    NOT NULL,
    opis                TEXT            NULL,
    datum_dogadjaja     DATE            NOT NULL,
    status              ENUM('Aktivan', 'Pronađen', 'Vraćen') NOT NULL DEFAULT 'Aktivan',
    kontakt             VARCHAR(100)    NULL,
    datum_kreiranja     DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    datum_izmjene       DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP
                                        ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (predmet_id),
    KEY idx_predmeti_korisnik (korisnik_id),
    KEY idx_predmeti_kategorija (kategorija_id),
    KEY idx_predmeti_lokacija (lokacija_id),
    KEY idx_predmeti_tip (tip),
    KEY idx_predmeti_status (status),
    KEY idx_predmeti_datum (datum_dogadjaja),
    FULLTEXT KEY ft_predmeti_tekst (naziv, opis),
    CONSTRAINT fk_predmeti_korisnik
        FOREIGN KEY (korisnik_id) REFERENCES korisnici (korisnik_id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_predmeti_kategorija
        FOREIGN KEY (kategorija_id) REFERENCES kategorije (kategorija_id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_predmeti_lokacija
        FOREIGN KEY (lokacija_id) REFERENCES lokacije (lokacija_id)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB
  DEFAULT CHARACTER SET = utf8mb4
  COLLATE = utf8mb4_unicode_ci;

-- ---------------------------------------------------------------------
-- 5. POKLAPANJA
--    Veza između jednog izgubljenog i jednog pronađenog predmeta.
--    procenat_slicnosti: rezultat MatchingService algoritma (0-100).
--    status: Predloženo | Potvrđeno | Odbijeno.
--    UNIQUE sprečava dupliranje istog para.
-- ---------------------------------------------------------------------
CREATE TABLE poklapanja (
    poklapanje_id       INT             NOT NULL AUTO_INCREMENT,
    izgubljeni_id       INT             NOT NULL,
    pronadjeni_id       INT             NOT NULL,
    procenat_slicnosti  DECIMAL(5, 2)   NOT NULL,
    status              ENUM('Predloženo', 'Potvrđeno', 'Odbijeno')
                                        NOT NULL DEFAULT 'Predloženo',
    datum_kreiranja     DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (poklapanje_id),
    UNIQUE KEY uq_poklapanja_par (izgubljeni_id, pronadjeni_id),
    KEY idx_poklapanja_status (status),
    CONSTRAINT fk_poklapanja_izgubljeni
        FOREIGN KEY (izgubljeni_id) REFERENCES predmeti (predmet_id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_poklapanja_pronadjeni
        FOREIGN KEY (pronadjeni_id) REFERENCES predmeti (predmet_id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT chk_poklapanja_razliciti
        CHECK (izgubljeni_id <> pronadjeni_id),
    CONSTRAINT chk_poklapanja_procenat
        CHECK (procenat_slicnosti BETWEEN 0 AND 100)
) ENGINE = InnoDB
  DEFAULT CHARACTER SET = utf8mb4
  COLLATE = utf8mb4_unicode_ci;

-- =====================================================================
--  TESTNI PODACI
-- =====================================================================

-- ---------------------------------------------------------------------
-- Korisnici (lozinke: admin123 / korisnik123, hash = SHA2(..., 256))
-- ---------------------------------------------------------------------
INSERT INTO korisnici
    (korisnik_id, ime, prezime, email, lozinka_hash, telefon, uloga)
VALUES
    (1, 'Admin', 'FindIt', 'admin@findit.rs',
     SHA2('admin123', 256), '033 555 100', 'Admin'),
    (2, 'Amar', 'Hodžić', 'amar@student.rs',
     SHA2('korisnik123', 256), '061 111 222', 'Korisnik'),
    (3, 'Lejla', 'Karić', 'lejla@student.rs',
     SHA2('korisnik123', 256), '062 333 444', 'Korisnik'),
    (4, 'Furkan', 'Bejtović', 'furkan.bejtovic@student.rs',
     SHA2('korisnik123', 256), '060 111 001', 'Korisnik'),
    (5, 'Belma', 'Mahmutović', 'belma.mahmutovic@student.rs',
     SHA2('korisnik123', 256), '060 111 002', 'Korisnik'),
    (6, 'Emin', 'Sulejmanović', 'emin.sulejmanovic@student.rs',
     SHA2('korisnik123', 256), '060 111 003', 'Korisnik'),
    (7, 'Almasa', 'Bogućanin', 'almasa.bogucanin@student.rs',
     SHA2('korisnik123', 256), '060 111 004', 'Korisnik'),
    (8, 'Bekim', 'Plojević', 'bekim.plojevic@student.rs',
     SHA2('korisnik123', 256), '060 111 005', 'Korisnik');

ALTER TABLE korisnici AUTO_INCREMENT = 9;

-- ---------------------------------------------------------------------
-- Kategorije
-- ---------------------------------------------------------------------
INSERT INTO kategorije (kategorija_id, naziv, opis) VALUES
    (1, 'Telefoni',              'Mobilni telefoni i pametni uredjaji'),
    (2, 'Novčanici',             'Novčanici, torbice i dokumenti u njima'),
    (3, 'Ključevi',              'Ključevi od stana, auta i fakulteta'),
    (4, 'Dokumenti',             'Lične karte, indeksi, studentske knjižice'),
    (5, 'Torbe i ruksaci',       'Torbe, ruksaci i putne torbe'),
    (6, 'Elektronika',           'Laptopi, tableti, slušalice i punjači'),
    (7, 'Odeća',                'Jakne, džemperi, šalovi i ostala odeća'),
    (8, 'Ostalo',                'Predmeti koji ne pripadaju drugim kategorijama');

ALTER TABLE kategorije AUTO_INCREMENT = 9;

-- ---------------------------------------------------------------------
-- Lokacije
-- ---------------------------------------------------------------------
INSERT INTO lokacije (lokacija_id, naziv, opis) VALUES
    (1, 'Amfiteatar A',          'Veliki amfiteatar u prizemlju'),
    (2, 'Biblioteka',            'Fakultetska biblioteka i čitaonica'),
    (3, 'Kantina',               'Studentska kantina i prostor za odmor'),
    (4, 'Park ispred fakulteta', 'Zelena površina i klupe ispred zgrade'),
    (5, 'Sportski centar',       'Sala i svlačionice sportskog centra'),
    (6, 'Parking',               'Parking prostor oko fakulteta'),
    (7, 'Studentski dom',        'Prostorije studentskog doma');

ALTER TABLE lokacije AUTO_INCREMENT = 8;

-- ---------------------------------------------------------------------
-- Predmeti
--   Par 1 (Samsung telefon)         -> izgubljen (2) / nađen (3)
--   Par 2 (ključevi)                -> izgubljen (3) / nađen (4)
--   Par 3 (novčanik, vraćen)        -> izgubljen (2) / nađen (3)
-- ---------------------------------------------------------------------
INSERT INTO predmeti
    (predmet_id, korisnik_id, kategorija_id, lokacija_id, tip, naziv, opis,
     datum_dogadjaja, status, kontakt)
VALUES
    (1, 2, 1, 2, 'Izgubljeno', 'Samsung Galaxy S21 crni',
     'Crni telefon sa providnom maskom i napuklim ekranom u donjem desnom uglu. Na pozadini je tamna fotografija.',
     '2026-11-18', 'Aktivan', 'amar@student.rs'),

    (2, 3, 1, 2, 'Nađeno', 'Crni Samsung telefon',
     'Pronađen crni Samsung telefon u čitaonici biblioteke, sa providnom maskom. Predat dežurnom bibliotekaru.',
     '2026-11-19', 'Aktivan', 'lejla@student.rs'),

    (3, 2, 3, 3, 'Izgubljeno', 'Svežanj ključeva sa crvenim privjeskom',
     'Tri ključa na prstenu sa crvenim privjeskom u obliku auta. Izgubljeni nakon ručka u kantini.',
     '2026-11-15', 'Aktivan', 'amar@student.rs'),

    (4, 3, 3, 4, 'Nađeno', 'Ključevi sa crvenim privjeskom',
     'Nađen svežanj od tri ključa sa crvenim privjeskom na klupi u parku ispred fakulteta.',
     '2026-11-16', 'Aktivan', 'lejla@student.rs'),

    (5, 2, 2, 1, 'Izgubljeno', 'Smeđi kožni novčanik',
     'Smeđi kožni novčanik sa studentskom karticom i manjim iznosom novca. Izgubljen u amfiteatru A.',
     '2026-11-10', 'Vraćen', 'amar@student.rs'),

    (6, 3, 2, 1, 'Nađeno', 'Kožni novčanik smeđe boje',
     'Pronađen smeđi kožni novčanik u amfiteatru A nakon predavanja. Vlasniku vraćen isti dan.',
     '2026-11-11', 'Vraćen', 'lejla@student.rs'),

    (7, 2, 5, 6, 'Izgubljeno', 'Crni ruksak Nike',
     'Crni ruksak marke Nike sa sivim detaljima, u njemu laptop i punjač. Izgubljen na parkingu.',
     '2026-11-21', 'Aktivan', 'amar@student.rs'),

    (8, 3, 6, 5, 'Nađeno', 'Bežične slušalice JBL',
     'Nađene bele bežične slušalice JBL u svlačionici sportskog centra.',
     '2026-11-20', 'Aktivan', 'lejla@student.rs');

ALTER TABLE predmeti AUTO_INCREMENT = 9;

-- ---------------------------------------------------------------------
-- Poklapanja (rezultati algoritma uparivanja)
-- ---------------------------------------------------------------------
INSERT INTO poklapanja
    (poklapanje_id, izgubljeni_id, pronadjeni_id, procenat_slicnosti, status)
VALUES
    (1, 1, 2, 92.50, 'Predloženo'),
    (2, 3, 4, 88.00, 'Predloženo'),
    (3, 5, 6, 95.00, 'Potvrđeno');

ALTER TABLE poklapanja AUTO_INCREMENT = 4;

-- =====================================================================
--  KONTROLA NAKON IMPORTA (opcionalno - otkomentarisati u phpMyAdmin)
-- =====================================================================
-- SHOW TABLES;
-- SELECT COUNT(*) AS korisnici FROM korisnici;
-- SELECT COUNT(*) AS kategorije FROM kategorije;
-- SELECT COUNT(*) AS lokacije FROM lokacije;
-- SELECT COUNT(*) AS predmeti FROM predmeti;
-- SELECT COUNT(*) AS poklapanja FROM poklapanja;
--
-- SELECT p.predmet_id, p.tip, p.naziv, k.naziv AS kategorija,
--        l.naziv AS lokacija, p.datum_dogadjaja, p.status
-- FROM predmeti p
-- JOIN kategorije k ON k.kategorija_id = p.kategorija_id
-- JOIN lokacije l ON l.lokacija_id = p.lokacija_id
-- ORDER BY p.datum_dogadjaja DESC;
