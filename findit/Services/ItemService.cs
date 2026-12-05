using FindIt.DataAccess;
using FindIt.Models;

namespace FindIt.Services;

/// <summary>
/// Poslovna logika nad predmetima: validacija i provjera prava pristupa.
/// </summary>
public class ItemService
{
    private readonly ItemRepository _itemRepository = new();
    private readonly LookupRepository _lookupRepository = new();

    public Task<List<Predmet>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _itemRepository.GetAllAsync(cancellationToken);
    }

    public Task<List<Kategorija>> GetKategorijeAsync(CancellationToken cancellationToken = default)
    {
        return _lookupRepository.GetKategorijeAsync(cancellationToken);
    }

    public Task<List<Lokacija>> GetLokacijeAsync(CancellationToken cancellationToken = default)
    {
        return _lookupRepository.GetLokacijeAsync(cancellationToken);
    }

    /// <summary>
    /// Upisuje novi ili ažurira postojeći predmet.
    /// Novi predmet uvijek dobija trenutno prijavljenog korisnika kao vlasnika.
    /// </summary>
    /// <returns>ID sačuvanog predmeta.</returns>
    public async Task<int> SacuvajAsync(
        Predmet predmet,
        int trenutniKorisnikId,
        bool jeAdmin,
        CancellationToken cancellationToken = default)
    {
        Validiraj(predmet);
        Normalizuj(predmet);

        if (predmet.PredmetId == 0)
        {
            predmet.KorisnikId = trenutniKorisnikId;
            return await _itemRepository.InsertAsync(predmet, cancellationToken);
        }

        Predmet postojeci = await _itemRepository.GetByIdAsync(predmet.PredmetId, cancellationToken)
            ?? throw new InvalidOperationException("Predmet više ne postoji u bazi.");

        if (!jeAdmin && postojeci.KorisnikId != trenutniKorisnikId)
        {
            throw new UnauthorizedAccessException("Možete mijenjati samo svoje predmete.");
        }

        // Vlasnik se ne mijenja prilikom izmjene (ni admin ga ne preuzima).
        predmet.KorisnikId = postojeci.KorisnikId;

        bool izmijenjen = await _itemRepository.UpdateAsync(predmet, cancellationToken);

        if (!izmijenjen)
        {
            throw new InvalidOperationException("Predmet nije moguće sačuvati. Pokušajte ponovo.");
        }

        return predmet.PredmetId;
    }

    /// <summary>
    /// Briše predmet uz provjeru vlasništva (admin može sve).
    /// </summary>
    public async Task ObrisiAsync(
        int predmetId,
        int trenutniKorisnikId,
        bool jeAdmin,
        CancellationToken cancellationToken = default)
    {
        Predmet postojeci = await _itemRepository.GetByIdAsync(predmetId, cancellationToken)
            ?? throw new InvalidOperationException("Predmet više ne postoji u bazi.");

        if (!jeAdmin && postojeci.KorisnikId != trenutniKorisnikId)
        {
            throw new UnauthorizedAccessException("Možete brisati samo svoje predmete.");
        }

        bool obrisan = await _itemRepository.DeleteAsync(predmetId, cancellationToken);

        if (!obrisan)
        {
            throw new InvalidOperationException("Predmet nije moguće obrisati. Pokušajte ponovo.");
        }
    }

    private static void Validiraj(Predmet predmet)
    {
        if (string.IsNullOrWhiteSpace(predmet.Naziv))
        {
            throw new ArgumentException("Naziv predmeta je obavezan.");
        }

        if (predmet.Naziv.Length > 150)
        {
            throw new ArgumentException("Naziv može imati najviše 150 znakova.");
        }

        if (Array.IndexOf(TipPredmeta.Svi, predmet.Tip) < 0)
        {
            throw new ArgumentException("Tip predmeta nije ispravan.");
        }

        if (Array.IndexOf(StatusPredmeta.Svi, predmet.Status) < 0)
        {
            throw new ArgumentException("Status predmeta nije ispravan.");
        }

        if (predmet.KategorijaId <= 0)
        {
            throw new ArgumentException("Kategorija je obavezna.");
        }

        if (predmet.LokacijaId <= 0)
        {
            throw new ArgumentException("Lokacija je obavezna.");
        }

        if (predmet.DatumDogadjaja.Date > DateTime.Today)
        {
            throw new ArgumentException("Datum događaja ne može biti u budućnosti.");
        }

        if (predmet.Kontakt is { Length: > 100 })
        {
            throw new ArgumentException("Kontakt može imati najviše 100 znakova.");
        }
    }

    private static void Normalizuj(Predmet predmet)
    {
        predmet.Naziv = predmet.Naziv.Trim();
        predmet.Opis = string.IsNullOrWhiteSpace(predmet.Opis) ? null : predmet.Opis.Trim();
        predmet.Kontakt = string.IsNullOrWhiteSpace(predmet.Kontakt) ? null : predmet.Kontakt.Trim();
        predmet.DatumDogadjaja = predmet.DatumDogadjaja.Date;
    }
}
