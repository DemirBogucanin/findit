using System.Globalization;
using System.Text;
using FindIt.DataAccess;
using FindIt.Models;

namespace FindIt.Services;

/// <summary>
/// Prikuplja statistiku i pravi CSV izveštaj.
/// </summary>
public class StatisticsService
{
    private readonly StatisticsRepository _repository = new();

    public Task<StatistikaSa> GetSaAsync(CancellationToken cancellationToken = default)
    {
        return _repository.GetSaAsync(cancellationToken);
    }

    public Task<List<StatistikaPoKategoriji>> GetPoKategorijamaAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetPoKategorijamaAsync(cancellationToken);
    }

    public Task<List<StatistikaPoLokaciji>> GetPoLokacijamaAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetPoLokacijamaAsync(cancellationToken);
    }

    public Task<List<StatistikaPoMesecu>> GetPoMesecimaAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetPoMesecimaAsync(cancellationToken);
    }

    /// <summary>
    /// Izvozi kompletnu statistiku u CSV fajl (UTF-8 sa BOM-om, tačka-zarez kao separator).
    /// </summary>
    public async Task IzveziCsvAsync(string putanja, CancellationToken cancellationToken = default)
    {
        StatistikaSa sa = await GetSaAsync(cancellationToken);
        List<StatistikaPoKategoriji> kategorije = await GetPoKategorijamaAsync(cancellationToken);
        List<StatistikaPoLokaciji> lokacije = await GetPoLokacijamaAsync(cancellationToken);
        List<StatistikaPoMesecu> meseci = await GetPoMesecimaAsync(cancellationToken);

        StringBuilder csv = new();
        csv.AppendLine("FindIt - statistika");
        csv.AppendLine("Izvezeno;" + DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture));
        csv.AppendLine();

        csv.AppendLine("SAZETAK");
        csv.AppendLine("Pokazatelj;Vrednost");
        csv.AppendLine("Ukupno predmeta;" + sa.UkupnoPredmeta.ToString(CultureInfo.InvariantCulture));
        csv.AppendLine("Izgubljeno;" + sa.Izgubljeno.ToString(CultureInfo.InvariantCulture));
        csv.AppendLine("Nađeno;" + sa.Nadjeno.ToString(CultureInfo.InvariantCulture));
        csv.AppendLine("Aktivno;" + sa.Aktivno.ToString(CultureInfo.InvariantCulture));
        csv.AppendLine("Pronađeno;" + sa.Pronadjeno.ToString(CultureInfo.InvariantCulture));
        csv.AppendLine("Vraćeno;" + sa.Vraceno.ToString(CultureInfo.InvariantCulture));
        csv.AppendLine("Korisnika;" + sa.UkupnoKorisnika.ToString(CultureInfo.InvariantCulture));
        csv.AppendLine("Poklapanja;" + sa.UkupnoPoklapanja.ToString(CultureInfo.InvariantCulture));
        csv.AppendLine("Potvrđena poklapanja;" + sa.PotvrdjenoPoklapanja.ToString(CultureInfo.InvariantCulture));
        csv.AppendLine("Uspešnost poklapanja (%);" + sa.ProcenatPoklapanja.ToString("0.00", CultureInfo.InvariantCulture));
        csv.AppendLine("Vraćeno (%);" + sa.ProcenatUspeha.ToString("0.00", CultureInfo.InvariantCulture));
        csv.AppendLine();

        csv.AppendLine("PO KATEGORIJAMA");
        csv.AppendLine("Kategorija;Ukupno;Izgubljeno;Nađeno;Vraćeno");
        foreach (StatistikaPoKategoriji stavka in kategorije)
        {
            csv.AppendLine(string.Join(';',
                Citat(stavka.Naziv),
                stavka.Ukupno.ToString(CultureInfo.InvariantCulture),
                stavka.Izgubljeno.ToString(CultureInfo.InvariantCulture),
                stavka.Nadjeno.ToString(CultureInfo.InvariantCulture),
                stavka.Vraceno.ToString(CultureInfo.InvariantCulture)));
        }
        csv.AppendLine();

        csv.AppendLine("PO LOKACIJAMA");
        csv.AppendLine("Lokacija;Ukupno;Vraćeno");
        foreach (StatistikaPoLokaciji stavka in lokacije)
        {
            csv.AppendLine(string.Join(';',
                Citat(stavka.Naziv),
                stavka.Ukupno.ToString(CultureInfo.InvariantCulture),
                stavka.Vraceno.ToString(CultureInfo.InvariantCulture)));
        }
        csv.AppendLine();

        csv.AppendLine("PO MESECIMA");
        csv.AppendLine("Mesec;Ukupno;Vraćeno");
        foreach (StatistikaPoMesecu stavka in meseci)
        {
            csv.AppendLine(string.Join(';',
                Citat(stavka.Mesec),
                stavka.Ukupno.ToString(CultureInfo.InvariantCulture),
                stavka.Vraceno.ToString(CultureInfo.InvariantCulture)));
        }

        await File.WriteAllTextAsync(
            putanja,
            csv.ToString(),
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: true),
            cancellationToken);
    }

    private static string Citat(string vrednost)
    {
        return "\"" + vrednost.Replace("\"", "\"\"") + "\"";
    }
}
