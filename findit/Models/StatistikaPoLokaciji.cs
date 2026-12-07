namespace FindIt.Models;

/// <summary>
/// Statistika predmeta po lokacijama.
/// </summary>
public class StatistikaPoLokaciji
{
    public string Naziv { get; set; } = string.Empty;

    public int Ukupno { get; set; }

    public int Vraceno { get; set; }
}
