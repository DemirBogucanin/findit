namespace FindIt.Models;

/// <summary>
/// Statistika predmeta po kategorijama.
/// </summary>
public class StatistikaPoKategoriji
{
    public string Naziv { get; set; } = string.Empty;

    public int Ukupno { get; set; }

    public int Izgubljeno { get; set; }

    public int Nadjeno { get; set; }

    public int Vraceno { get; set; }
}
