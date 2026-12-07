namespace FindIt.Models;

/// <summary>
/// Statistika predmeta po mesecima.
/// </summary>
public class StatistikaPoMesecu
{
    /// <summary>Mesec u formatu <c>yyyy-MM</c>.</summary>
    public string Mesec { get; set; } = string.Empty;

    public int Ukupno { get; set; }

    public int Vraceno { get; set; }
}
