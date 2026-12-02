namespace FindIt.Models;

/// <summary>
/// Dozvoljene vrijednosti kolone <c>status</c> u tabeli <c>predmeti</c>.
/// </summary>
public static class StatusPredmeta
{
    public const string Aktivan = "Aktivan";
    public const string Pronadjen = "Pronađen";
    public const string Vracen = "Vraćen";

    public static readonly string[] Svi = { Aktivan, Pronadjen, Vracen };
}
