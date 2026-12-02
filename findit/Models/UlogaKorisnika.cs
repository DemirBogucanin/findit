namespace FindIt.Models;

/// <summary>
/// Dozvoljene vrijednosti kolone <c>uloga</c> u tabeli <c>korisnici</c>.
/// </summary>
public static class UlogaKorisnika
{
    public const string Admin = "Admin";
    public const string Korisnik = "Korisnik";

    public static readonly string[] Sve = { Admin, Korisnik };
}
