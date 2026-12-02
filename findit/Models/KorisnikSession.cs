namespace FindIt.Models;

/// <summary>
/// Podaci o trenutno prijavljenom korisniku.
/// Biće popunjeno nakon uspješne prijave u Koraku 3.
/// </summary>
public static class KorisnikSession
{
    public const int NijePrijavljenId = -1;

    public static int KorisnikId { get; set; } = NijePrijavljenId;

    public static string Ime { get; set; } = string.Empty;

    public static string Prezime { get; set; } = string.Empty;

    public static string Email { get; set; } = string.Empty;

    public static string Uloga { get; set; } = string.Empty;

    public static bool IsLoggedIn => KorisnikId != NijePrijavljenId;

    public static string PunoIme => $"{Ime} {Prezime}".Trim();

    public static void Logout()
    {
        KorisnikId = NijePrijavljenId;
        Ime = string.Empty;
        Prezime = string.Empty;
        Email = string.Empty;
        Uloga = string.Empty;
    }
}
