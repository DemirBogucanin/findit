namespace FindIt.Models;

/// <summary>
/// Model reda tabele <c>predmeti</c>.
/// </summary>
public class Predmet
{
    public int PredmetId { get; set; }

    public int KorisnikId { get; set; }

    public int KategorijaId { get; set; }

    public int LokacijaId { get; set; }

    /// <summary>
    /// Vrijednost iz <see cref="TipPredmeta"/>.
    /// </summary>
    public string Tip { get; set; } = TipPredmeta.Izgubljeno;

    public string Naziv { get; set; } = string.Empty;

    public string? Opis { get; set; }

    public DateTime DatumDogadjaja { get; set; } = DateTime.Today;

    /// <summary>
    /// Vrijednost iz <see cref="StatusPredmeta"/>.
    /// </summary>
    public string Status { get; set; } = StatusPredmeta.Aktivan;

    public string? Kontakt { get; set; }

    public DateTime DatumKreiranja { get; set; } = DateTime.Now;

    public DateTime DatumIzmjene { get; set; } = DateTime.Now;

    // Dodatna polja koja puni JOIN upit (prikaz u DataGridView-u).
    public string KorisnikPunoIme { get; set; } = string.Empty;

    public string KategorijaNaziv { get; set; } = string.Empty;

    public string LokacijaNaziv { get; set; } = string.Empty;

    public bool JeIzgubljen => Tip == TipPredmeta.Izgubljeno;
}
