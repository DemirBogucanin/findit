# FindIt

Informacioni sistem za evidenciju, pretragu i automatsko uparivanje izgubljenih i pronađenih predmeta.

## Tehnologije

- C# Windows Forms
- .NET 8 (ciljano; trenutni projekat je .NET Framework 4.7.2 i biće migriran u Koraku 2)
- MySQL / MariaDB (XAMPP)
- `MySql.Data` (Connector/NET), parametrizovani upiti

## Struktura projekta

```
findit/
├── database/                 # SQL skripte i dokumentacija baze
│   └── findit_db_korak1.sql  # DDL + testni podaci (Korak 1)
├── findit/                   # C# WinForms projekat
├── findit.slnx               # Solution
└── README.md
```

## Baza podataka

Baza `findit_db` sadrži 5 povezanih tabela: `korisnici`, `kategorije`, `lokacije`, `predmeti` i `poklapanja`.

Import (phpMyAdmin): izabrati bazu `findit_db` → **Import** → `database/findit_db_korak1.sql` → **Go**.

Ili preko komandne linije:

```bash
mysql -u root --default-character-set=utf8mb4 < database/findit_db_korak1.sql
```

Testni nalozi:

| Email | Lozinka | Uloga |
|---|---|---|
| `admin@findit.ba` | `admin123` | Admin |
| `amar@student.ba` | `korisnik123` | Korisnik |
| `lejla@student.ba` | `korisnik123` | Korisnik |

> Lozinke se u bazi čuvaju kao SHA-256 hash, ne kao običan tekst.

## Plan razvoja

- [x] **Korak 1** — Dizajn MySQL baze (DDL, PK/FK, indeksi, testni podaci)
- [ ] **Korak 2** — .NET 8 struktura projekta, `DatabaseConnection`, modeli
- [ ] **Korak 3** — Prijava i registracija (`loginFrm`, `UserRepository`)
- [ ] **Korak 4** — Glavna forma i CRUD nad predmetima (`mainFrm`, `ItemRepository`)
- [ ] **Korak 5** — Napredna pretraga i automatsko uparivanje (`MatchingService`)
- [ ] **Korak 6** — Statistika, izveštaji i verifikacija statusa „Vraćeno“

## Predmet

Poslovni informacioni sistemi — fakultetski projekat.
