# FindIt

Informacioni sistem za evidenciju, pretragu i automatsko uparivanje izgubljenih i pronađenih predmeta.

## Tehnologije

- C# / .NET 8 (`net8.0-windows`) Windows Forms
- MySQL / MariaDB (XAMPP)
- `MySql.Data` (Connector/NET) preko NuGet paketa, parametrizovani upiti
- Slojevita arhitektura: `Models`, `DataAccess`, `Services`, `Forms`

## Struktura projekta

```
findit/
├── database/                     # SQL skripte
│   ├── findit_db_korak1.sql      # DDL + testni podaci (Korak 1)
│   └── legacy/                   # starije skripte (samo za referencu)
├── findit/                       # C# WinForms projekat
│   ├── DataAccess/               # DatabaseConnection, repozitorijumi
│   ├── Forms/                    # prijava, registracija, glavna forma, unos/izmjena predmeta
│   ├── Models/                   # domen modeli i konstante statusa
│   ├── Services/                 # poslovna logika (autentifikacija, predmeti, hash lozinki)
│   ├── appsettings.json          # connection string
│   └── findit.csproj
├── global.json                   # pinovana .NET 8 SDK verzija
├── findit.sln                    # Solution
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
| `admin@findit.rs` | `admin123` | Admin |
| `amar@student.rs` | `korisnik123` | Korisnik |
| `lejla@student.rs` | `korisnik123` | Korisnik |

> Lozinke se u bazi čuvaju kao SHA-256 hash, ne kao običan tekst.

## Pokretanje

```bash
dotnet restore
dotnet build findit/findit.csproj
dotnet run --project findit/findit.csproj
```

Provjera konekcije bez pokretanja forme:

```bash
dotnet run --project findit/findit.csproj -- --test-db
```

Connection string se nalazi u `findit/appsettings.json` (ključ `findit_db`) i automatski se kopira pored izvršne datoteke.

## Funkcionalnosti (Koraci 3–4)

- Prijava postojećih korisnika i registracija novih naloga; lozinke se čuvaju kao SHA-256 hash.
- Uloge `Admin` i `Korisnik`: korisnik mijenja i briše samo svoje predmete, Admin može sve.
- Glavna forma prikazuje sve predmete u `DataGridView` (tip, naziv, kategorija, lokacija, datum, status, kontakt).
- Dodavanje, izmjena (dvoklik na red) i brisanje predmeta kroz forme; svi upiti su parametrizovani.
- Odjava vraća korisnika na formu za prijavu.

## Plan razvoja

- [x] **Korak 1** — Dizajn MySQL baze (DDL, PK/FK, indeksi, testni podaci)
- [x] **Korak 2** — .NET 8 struktura projekta, `DatabaseConnection`, modeli
- [x] **Korak 3** — Prijava i registracija (`loginFrm`, `UserRepository`)
- [x] **Korak 4** — Glavna forma i CRUD nad predmetima (`mainFrm`, `ItemRepository`)
- [ ] **Korak 5** — Napredna pretraga i automatsko uparivanje (`MatchingService`)
- [ ] **Korak 6** — Statistika, izveštaji i verifikacija statusa „Vraćeno“

## Predmet

Poslovni informacioni sistemi — fakultetski projekat.
