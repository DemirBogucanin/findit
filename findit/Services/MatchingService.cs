using System.Text;
using FindIt.DataAccess;
using FindIt.Models;

namespace FindIt.Services;

/// <summary>
/// Algoritam automatskog uparivanja izgubljenih i pronađenih predmeta.
/// Sličnost se računa na osnovu kategorije, lokacije, datuma i teksta.
/// </summary>
public class MatchingService
{
    private const decimal MinimalnaSlicnost = 40m;

    private static readonly HashSet<string> StopReci = new(StringComparer.Ordinal)
    {
        "i", "u", "na", "sa", "od", "za", "je", "se", "su", "da", "ne", "li",
        "do", "po", "iz", "kao", "koji", "koja", "koje", "o", "a", "te", "ni",
        "ali", "ili", "kod", "pri", "pre", "the", "and", "of", "to", "in"
    };

    private readonly ItemRepository _itemRepository = new();
    private readonly MatchingRepository _matchingRepository = new();

    /// <summary>
    /// Pronalazi kandidate, čuva predloge poklapanja i vraća sva poklapanja
    /// za dati predmet (uključujući ranije potvrđena/odbijena).
    /// </summary>
    public async Task<List<Poklapanje>> PronadjiIPredloziAsync(
        int predmetId,
        CancellationToken cancellationToken = default)
    {
        Predmet? predmet = await _itemRepository.GetByIdAsync(predmetId, cancellationToken);

        if (predmet is null || predmet.Status == StatusPredmeta.Vracen)
        {
            return await _matchingRepository.GetZaPredmetAsync(predmetId, cancellationToken);
        }

        string suprotniTip = predmet.Tip == TipPredmeta.Izgubljeno
            ? TipPredmeta.Nadjeno
            : TipPredmeta.Izgubljeno;

        List<Predmet> kandidati = await _itemRepository.GetByTipAsync(
            suprotniTip,
            predmetId,
            cancellationToken);

        foreach (Predmet kandidat in kandidati)
        {
            decimal procenat = IzracunajSlicnost(predmet, kandidat);

            if (procenat < MinimalnaSlicnost)
            {
                continue;
            }

            int izgubljeniId = predmet.Tip == TipPredmeta.Izgubljeno
                ? predmet.PredmetId
                : kandidat.PredmetId;

            int pronadjeniId = predmet.Tip == TipPredmeta.Izgubljeno
                ? kandidat.PredmetId
                : predmet.PredmetId;

            await _matchingRepository.SacuvajPredlogAsync(
                izgubljeniId,
                pronadjeniId,
                procenat,
                cancellationToken);
        }

        return await _matchingRepository.GetZaPredmetAsync(predmetId, cancellationToken);
    }

    public Task<List<Poklapanje>> GetZaPredmetAsync(
        int predmetId,
        CancellationToken cancellationToken = default)
    {
        return _matchingRepository.GetZaPredmetAsync(predmetId, cancellationToken);
    }

    /// <summary>
    /// Potvrđuje predlog. Dozvoljeno je vlasnicima oba predmeta i administratoru.
    /// </summary>
    public async Task PotvrdiAsync(
        int poklapanjeId,
        int trenutniKorisnikId,
        bool jeAdmin,
        CancellationToken cancellationToken = default)
    {
        Poklapanje poklapanje = await DajPoklapanjeUzProvjeruAsync(
            poklapanjeId,
            trenutniKorisnikId,
            jeAdmin,
            cancellationToken);

        if (poklapanje.Status == StatusPoklapanja.Potvrdjeno)
        {
            return;
        }

        if (poklapanje.Status == StatusPoklapanja.Odbijeno)
        {
            throw new InvalidOperationException("Odbijeno poklapanje nije moguće potvrditi.");
        }

        await _matchingRepository.PotvrdiAsync(poklapanje, cancellationToken);
    }

    /// <summary>
    /// Odbija predlog. Dozvoljeno je vlasnicima oba predmeta i administratoru.
    /// </summary>
    public async Task OdbijAsync(
        int poklapanjeId,
        int trenutniKorisnikId,
        bool jeAdmin,
        CancellationToken cancellationToken = default)
    {
        Poklapanje poklapanje = await DajPoklapanjeUzProvjeruAsync(
            poklapanjeId,
            trenutniKorisnikId,
            jeAdmin,
            cancellationToken);

        if (poklapanje.Status != StatusPoklapanja.Predlozeno)
        {
            throw new InvalidOperationException("Samo predloženo poklapanje može biti odbijeno.");
        }

        bool odbijeno = await _matchingRepository.OdbijAsync(poklapanjeId, cancellationToken);

        if (!odbijeno)
        {
            throw new InvalidOperationException("Poklapanje nije moguće odbiti. Pokušajte ponovo.");
        }
    }

    /// <summary>
    /// Izračunava procenat sličnosti dva predmeta (0–100).
    /// Kategorija nosi 30, lokacija 20, datum 20 i tekst 30 poena.
    /// </summary>
    public static decimal IzracunajSlicnost(Predmet prvi, Predmet drugi)
    {
        double kategorija = prvi.KategorijaId == drugi.KategorijaId ? 30 : 0;
        double lokacija = prvi.LokacijaId == drugi.LokacijaId ? 20 : 0;

        int dana = Math.Abs((prvi.DatumDogadjaja.Date - drugi.DatumDogadjaja.Date).Days);

        double datum = dana switch
        {
            0 => 20,
            1 => 19,
            2 => 18,
            <= 4 => 15,
            <= 7 => 11,
            <= 10 => 8,
            <= 14 => 5,
            <= 21 => 2,
            _ => 0
        };

        double tekst = 30 * TekstualnaSlicnost(prvi, drugi);
        decimal rezultat = (decimal)Math.Round(kategorija + lokacija + datum + tekst, 2);

        return Math.Clamp(rezultat, 0m, 100m);
    }

    private async Task<Poklapanje> DajPoklapanjeUzProvjeruAsync(
        int poklapanjeId,
        int trenutniKorisnikId,
        bool jeAdmin,
        CancellationToken cancellationToken)
    {
        Poklapanje poklapanje = await _matchingRepository.GetByIdAsync(poklapanjeId, cancellationToken)
            ?? throw new InvalidOperationException("Poklapanje više ne postoji u bazi.");

        if (!jeAdmin &&
            poklapanje.IzgubljeniKorisnikId != trenutniKorisnikId &&
            poklapanje.PronadjeniKorisnikId != trenutniKorisnikId)
        {
            throw new UnauthorizedAccessException("Možete menjati samo poklapanja svojih predmeta.");
        }

        return poklapanje;
    }

    private static double TekstualnaSlicnost(Predmet prvi, Predmet drugi)
    {
        HashSet<string> prviTokeni = Tokeni(prvi);
        HashSet<string> drugiTokeni = Tokeni(drugi);

        if (prviTokeni.Count == 0 || drugiTokeni.Count == 0)
        {
            return 0;
        }

        int presek = prviTokeni.Intersect(drugiTokeni).Count();
        int unija = prviTokeni.Union(drugiTokeni).Count();

        return unija == 0 ? 0 : (double)presek / unija;
    }

    private static HashSet<string> Tokeni(Predmet predmet)
    {
        string tekst = $"{predmet.Naziv} {predmet.Opis}";
        StringBuilder bezDiakritika = new(tekst.Length);

        foreach (char znak in tekst.ToLowerInvariant())
        {
            bezDiakritika.Append(znak switch
            {
                'č' or 'ć' => 'c',
                'ž' => 'z',
                'š' => 's',
                'đ' => 'd',
                _ => znak
            });
        }

        char[] separatori =
        {
            ' ', '\t', '\r', '\n', '.', ',', ';', ':', '!', '?', '(', ')',
            '[', ']', '{', '}', '/', '\\', '-', '_', '"', '\'', '+', '*', '='
        };

        return bezDiakritika
            .ToString()
            .Split(separatori, StringSplitOptions.RemoveEmptyEntries)
            .Where(token => token.Length >= 2 && !StopReci.Contains(token))
            .ToHashSet(StringComparer.Ordinal);
    }
}
