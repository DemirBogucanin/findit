namespace FindIt.Models;

/// <summary>
/// Dozvoljene vrednosti kolone <c>status</c> u tabeli <c>predmeti</c>.
/// </summary>
public static class StatusPredmeta
{
    public const string Aktivan = "Aktivan";
    public const string Pronadjen = "Pronađen";
    public const string Vracen = "Vraćen";

    public static readonly string[] Svi = { Aktivan, Pronadjen, Vracen };

    /// <summary>
    /// Statusi koje korisnik može izabrati pri unosu ili izmeni.
    /// Status „Vraćen“ se postavlja isključivo posebnom akcijom.
    /// </summary>
    public static readonly string[] SviZaUnos = { Aktivan, Pronadjen };
}
