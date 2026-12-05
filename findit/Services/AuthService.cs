using System.Net.Mail;
using FindIt.DataAccess;
using FindIt.Models;
using MySql.Data.MySqlClient;

namespace FindIt.Services;

/// <summary>
/// Poslovna logika za prijavu i registraciju korisnika.
/// Lozinke se porede isključivo preko SHA-256 hasha.
/// </summary>
public class AuthService
{
    private readonly UserRepository _userRepository = new();

    /// <summary>
    /// Provjerava kredencijale. Vraća korisnika ako su ispravni, inače <c>null</c>.
    /// </summary>
    public async Task<Korisnik?> PrijaviAsync(
        string email,
        string lozinka,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(lozinka))
        {
            return null;
        }

        Korisnik? korisnik = await _userRepository.GetByEmailAsync(email.Trim(), cancellationToken);

        if (korisnik is null || !PasswordHasher.Verify(lozinka, korisnik.LozinkaHash))
        {
            return null;
        }

        return korisnik;
    }

    /// <summary>
    /// Registruje novog korisnika sa ulogom <see cref="UlogaKorisnika.Korisnik"/>.
    /// Baca <see cref="ArgumentException"/> za neispravne podatke i
    /// <see cref="InvalidOperationException"/> ako email već postoji.
    /// </summary>
    public async Task<Korisnik> RegistrujAsync(
        string ime,
        string prezime,
        string email,
        string lozinka,
        string potvrdaLozinke,
        string? telefon,
        CancellationToken cancellationToken = default)
    {
        ime = (ime ?? string.Empty).Trim();
        prezime = (prezime ?? string.Empty).Trim();
        email = (email ?? string.Empty).Trim().ToLowerInvariant();
        telefon = string.IsNullOrWhiteSpace(telefon) ? null : telefon.Trim();

        ValidirajPodatke(ime, prezime, email, lozinka, potvrdaLozinke, telefon);

        if (await _userRepository.EmailExistsAsync(email, cancellationToken))
        {
            throw new InvalidOperationException("Korisnik sa unijetim emailom već postoji.");
        }

        Korisnik korisnik = new()
        {
            Ime = ime,
            Prezime = prezime,
            Email = email,
            LozinkaHash = PasswordHasher.Hash(lozinka),
            Telefon = telefon,
            Uloga = UlogaKorisnika.Korisnik,
            DatumRegistracije = DateTime.Now
        };

        try
        {
            korisnik.KorisnikId = await _userRepository.InsertAsync(korisnik, cancellationToken);
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            // MySQL greška za narušeni UNIQUE indeks (email).
            throw new InvalidOperationException("Korisnik sa unijetim emailom već postoji.", ex);
        }

        return korisnik;
    }

    private static void ValidirajPodatke(
        string ime,
        string prezime,
        string email,
        string lozinka,
        string potvrdaLozinke,
        string? telefon)
    {
        if (ime.Length == 0)
        {
            throw new ArgumentException("Ime je obavezno.");
        }

        if (ime.Length > 50)
        {
            throw new ArgumentException("Ime može imati najviše 50 znakova.");
        }

        if (prezime.Length == 0)
        {
            throw new ArgumentException("Prezime je obavezno.");
        }

        if (prezime.Length > 50)
        {
            throw new ArgumentException("Prezime može imati najviše 50 znakova.");
        }

        if (email.Length == 0)
        {
            throw new ArgumentException("Email je obavezan.");
        }

        if (email.Length > 100)
        {
            throw new ArgumentException("Email može imati najviše 100 znakova.");
        }

        if (!MailAddress.TryCreate(email, out _))
        {
            throw new ArgumentException("Email nije ispravnog formata.");
        }

        if (string.IsNullOrEmpty(lozinka))
        {
            throw new ArgumentException("Lozinka je obavezna.");
        }

        if (lozinka.Length < 6)
        {
            throw new ArgumentException("Lozinka mora imati najmanje 6 znakova.");
        }

        if (lozinka.Length > 100)
        {
            throw new ArgumentException("Lozinka može imati najviše 100 znakova.");
        }

        if (!string.Equals(lozinka, potvrdaLozinke, StringComparison.Ordinal))
        {
            throw new ArgumentException("Lozinke se ne poklapaju.");
        }

        if (telefon is { Length: > 20 })
        {
            throw new ArgumentException("Telefon može imati najviše 20 znakova.");
        }
    }
}
