namespace FindIt.Models;

/// <summary>
/// Zbirni podaci za formu sa statistikom.
/// </summary>
public class StatistikaSa
{
    public int UkupnoPredmeta { get; set; }

    public int Izgubljeno { get; set; }

    public int Nadjeno { get; set; }

    public int Aktivno { get; set; }

    public int Pronadjeno { get; set; }

    public int Vraceno { get; set; }

    public int UkupnoKorisnika { get; set; }

    public int UkupnoPoklapanja { get; set; }

    public int PotvrdjenoPoklapanja { get; set; }

    /// <summary>Procenat vraćenih predmeta u odnosu na ukupan broj predmeta.</summary>
    public decimal ProcenatUspeha =>
        UkupnoPredmeta == 0
            ? 0
            : Math.Round(Vraceno * 100m / UkupnoPredmeta, 2);

    /// <summary>Procenat potvrđenih poklapanja u odnosu na sva poklapanja.</summary>
    public decimal ProcenatPoklapanja =>
        UkupnoPoklapanja == 0
            ? 0
            : Math.Round(PotvrdjenoPoklapanja * 100m / UkupnoPoklapanja, 2);
}
