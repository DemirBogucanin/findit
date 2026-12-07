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
│   ├── findit_db_korak1.sql      # DDL + testni podaci (Koraci 1-6)
│   └── legacy/                   # starije skripte (samo za referencu)
├── findit/                       # C# WinForms projekat
│   ├── DataAccess/               # DatabaseConnection, repozitorijumi
│   ├── Forms/                    # prijava, registracija, glavna forma, unos/izmena,
│   │                             # poklapanja i statistika
│   ├── Models/                   # domen modeli, filteri i konstante statusa
│   ├── Services/                 # poslovna logika (autentifikacija, predmeti,
│   │                             # uparivanje, statistika, hash lozinki)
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
| `furkan.bejtovic@student.rs` | `korisnik123` | Korisnik |
| `belma.mahmutovic@student.rs` | `korisnik123` | Korisnik |
| `emin.sulejmanovic@student.rs` | `korisnik123` | Korisnik |
| `almasa.bogucanin@student.rs` | `korisnik123` | Korisnik |
| `bekim.plojevic@student.rs` | `korisnik123` | Korisnik |

> Lozinke se u bazi čuvaju kao SHA-256 hash, ne kao običan tekst.

## Pokretanje

```bash
dotnet restore
dotnet build findit/findit.csproj
dotnet run --project findit/findit.csproj
```

Provera konekcije bez pokretanja forme:

```bash
dotnet run --project findit/findit.csproj -- --test-db
```

Connection string se nalazi u `findit/appsettings.json` (ključ `findit_db`) i automatski se kopira pored izvršne datoteke.

## Funkcionalnosti

### Koraci 3-4: prijava i CRUD

- Prijava postojećih korisnika i registracija novih naloga; lozinke se čuvaju kao SHA-256 hash.
- Uloge `Admin` i `Korisnik`: korisnik menja i briše samo svoje predmete, Admin može sve.
- Glavna forma prikazuje sve predmete u `DataGridView` (tip, naziv, kategorija, lokacija, datum, status, kontakt).
- Dodavanje, izmena (dvoklik na red) i brisanje predmeta kroz forme; svi upiti su parametrizovani.
- Odjava vraća korisnika na formu za prijavu.

### Korak 5: napredna pretraga i automatsko uparivanje

- Dinamična pretraga po tekstu (naziv ili opis), kategoriji, lokaciji, tipu, statusu i rasponu datuma.
- Pretraga se pokreće automatski, sa kratkim odlaganjem dok korisnik kuca.
- Opcija „Samo moji“ prikazuje isključivo predmete prijavljenog korisnika.
- Automatsko uparivanje izgubljenih i pronađenih predmeta po kategoriji, lokaciji, datumu i tekstu.
- Prikaz procenata sličnosti, potvrđivanje ili odbijanje predloga poklapanja.
- Potvrđeno poklapanje oba predmeta označava kao pronađene.

### Korak 6: statistika i status „Vraćen“

- Statistika po statusu, tipu, kategoriji, lokaciji i mesecu.
- Broj korisnika, poklapanja i potvrđenih poklapanja, uz procenat uspešnosti.
- Izvoz kompletnog izveštaja u CSV fajl (UTF-8).
- Status „Vraćen“ se postavlja posebnom akcijom, samo za pronađene predmete.
- Ako predmet ima potvrđeno poklapanje, i povezani predmet se označava kao vraćen.

## Plan razvoja

- [x] **Korak 1** — Dizajn MySQL baze (DDL, PK/FK, indeksi, testni podaci)
- [x] **Korak 2** — .NET 8 struktura projekta, `DatabaseConnection`, modeli
- [x] **Korak 3** — Prijava i registracija (`LoginForm`, `UserRepository`)
- [x] **Korak 4** — Glavna forma i CRUD nad predmetima (`MainForm`, `ItemRepository`)
- [x] **Korak 5** — Napredna pretraga i automatsko uparivanje (`MatchingService`)
- [x] **Korak 6** — Statistika, izveštaji i verifikacija statusa „Vraćen“

## Predmet

Poslovni informacioni sistemi — fakultetski projekat.
