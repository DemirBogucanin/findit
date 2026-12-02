namespace FindIt.Models;

/// <summary>
/// Model reda tabele <c>korisnici</c>.
/// </summary>
public class Korisnik
{
    public int KorisnikId { get; set; }

    public string Ime { get; set; } = string.Empty;

    public string Prezime { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// SHA-256 hash lozinke. Nikada se ne prikazuje u UI-u.
    /// </summary>
    public string LozinkaHash { get; set; } = string.Empty;

    public string? Telefon { get; set; }

    /// <summary>
    /// Vrijednost iz <see cref="UlogaKorisnika"/>.
    /// </summary>
    public string Uloga { get; set; } = UlogaKorisnika.Korisnik;

    public DateTime DatumRegistracije { get; set; }

    public string PunoIme => $"{Ime} {Prezime}".Trim();

    public bool JeAdmin => Uloga == UlogaKorisnika.Admin;
}
