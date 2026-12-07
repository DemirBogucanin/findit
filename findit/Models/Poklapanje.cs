namespace FindIt.Models;

/// <summary>
/// Model reda tabele <c>poklapanja</c>.
/// </summary>
public class Poklapanje
{
    public int PoklapanjeId { get; set; }

    public int IzgubljeniId { get; set; }

    public int PronadjeniId { get; set; }

    /// <summary>
    /// Rezultat algoritma uparivanja (0–100).
    /// </summary>
    public decimal ProcenatSlicnosti { get; set; }

    /// <summary>
    /// Vrednost iz <see cref="StatusPoklapanja"/>.
    /// </summary>
    public string Status { get; set; } = StatusPoklapanja.Predlozeno;

    public DateTime DatumKreiranja { get; set; } = DateTime.Now;

    // Dodatna polja koja puni JOIN upit (prikaz u DataGridView-u).
    public string IzgubljeniNaziv { get; set; } = string.Empty;

    public string PronadjeniNaziv { get; set; } = string.Empty;

    public int IzgubljeniKorisnikId { get; set; }

    public int PronadjeniKorisnikId { get; set; }
}
