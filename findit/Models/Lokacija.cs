namespace FindIt.Models;

/// <summary>
/// Model reda tabele <c>lokacije</c>.
/// </summary>
public class Lokacija
{
    public int LokacijaId { get; set; }

    public string Naziv { get; set; } = string.Empty;

    public string? Opis { get; set; }

    public override string ToString() => Naziv;
}
