namespace FindIt.Models;

/// <summary>
/// Dozvoljene vrijednosti kolone <c>status</c> u tabeli <c>poklapanja</c>.
/// </summary>
public static class StatusPoklapanja
{
    public const string Predlozeno = "Predloženo";
    public const string Potvrdjeno = "Potvrđeno";
    public const string Odbijeno = "Odbijeno";

    public static readonly string[] Svi = { Predlozeno, Potvrdjeno, Odbijeno };
}
