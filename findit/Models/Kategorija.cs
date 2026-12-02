namespace FindIt.Models;

/// <summary>
/// Model reda tabele <c>kategorije</c>.
/// </summary>
public class Kategorija
{
    public int KategorijaId { get; set; }

    public string Naziv { get; set; } = string.Empty;

    public string? Opis { get; set; }

    public override string ToString() => Naziv;
}
