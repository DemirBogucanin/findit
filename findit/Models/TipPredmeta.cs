namespace FindIt.Models;

/// <summary>
/// Dozvoljene vrijednosti kolone <c>tip</c> u tabeli <c>predmeti</c>.
/// </summary>
public static class TipPredmeta
{
    public const string Izgubljeno = "Izgubljeno";
    public const string Nadjeno = "Nađeno";

    public static readonly string[] Svi = { Izgubljeno, Nadjeno };

    /// <summary>
    /// Vraća suprotni tip (koristi se u algoritmu uparivanja).
    /// </summary>
    public static string Suprotni(string tip)
    {
        return tip == Izgubljeno ? Nadjeno : Izgubljeno;
    }
}
