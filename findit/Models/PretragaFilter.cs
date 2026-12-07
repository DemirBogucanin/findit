namespace FindIt.Models;

/// <summary>
/// Filter za naprednu pretragu predmeta. Sva polja su opciona.
/// </summary>
public class PretragaFilter
{
    /// <summary>Tekst koji se traži u nazivu ili opisu.</summary>
    public string? Tekst { get; set; }

    public int? KategorijaId { get; set; }

    public int? LokacijaId { get; set; }

    /// <summary>Vrednost iz <see cref="TipPredmeta"/>.</summary>
    public string? Tip { get; set; }

    /// <summary>Vrednost iz <see cref="StatusPredmeta"/>.</summary>
    public string? Status { get; set; }

    public DateTime? DatumOd { get; set; }

    public DateTime? DatumDo { get; set; }

    /// <summary>Ako je postavljeno, vraćaju se samo predmeti tog korisnika.</summary>
    public int? KorisnikId { get; set; }
}
