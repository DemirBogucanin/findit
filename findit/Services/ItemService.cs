using FindIt.DataAccess;
using FindIt.Models;

namespace FindIt.Services;

/// <summary>
/// Poslovna logika nad predmetima: validacija i provera prava pristupa.
/// </summary>
public class ItemService
{
    private readonly ItemRepository _itemRepository = new();
    private readonly LookupRepository _lookupRepository = new();
    private readonly MatchingRepository _matchingRepository = new();

    public Task<List<Predmet>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _itemRepository.GetAllAsync(cancellationToken);
    }

    public Task<List<Predmet>> PretraziAsync(
        PretragaFilter filter,
        CancellationToken cancellationToken = default)
    {
        return _itemRepository.SearchAsync(filter, cancellationToken);
    }

    public Task<Predmet?> GetByIdAsync(int predmetId, CancellationToken cancellationToken = default)
    {
        return _itemRepository.GetByIdAsync(predmetId, cancellationToken);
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
    /// Novi predmet uvek dobija trenutno prijavljenog korisnika kao vlasnika.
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
            if (predmet.Status == StatusPredmeta.Vracen)
            {
                throw new ArgumentException("Novi predmet ne može biti označen kao vraćen.");
            }

            predmet.KorisnikId = trenutniKorisnikId;
            return await _itemRepository.InsertAsync(predmet, cancellationToken);
        }

        Predmet postojeci = await _itemRepository.GetByIdAsync(predmet.PredmetId, cancellationToken)
            ?? throw new InvalidOperationException("Predmet više ne postoji u bazi.");

        if (!jeAdmin && postojeci.KorisnikId != trenutniKorisnikId)
        {
            throw new UnauthorizedAccessException("Možete menjati samo svoje predmete.");
        }

        if (predmet.Status == StatusPredmeta.Vracen && postojeci.Status != StatusPredmeta.Vracen)
        {
            throw new ArgumentException("Status „Vraćen“ se postavlja posebnom akcijom.");
        }

        if (postojeci.Status == StatusPredmeta.Vracen && predmet.Status != StatusPredmeta.Vracen)
        {
            throw new ArgumentException("Vraćen predmet se ne može ponovo aktivirati.");
        }

        // Vlasnik se ne menja prilikom izmene (ni admin ga ne preuzima).
        predmet.KorisnikId = postojeci.KorisnikId;

        bool izmenjen = await _itemRepository.UpdateAsync(predmet, cancellationToken);

        if (!izmenjen)
        {
            throw new InvalidOperationException("Predmet nije moguće sačuvati. Pokušajte ponovo.");
        }

        return predmet.PredmetId;
    }

    /// <summary>
    /// Označava predmet kao vraćen. Predmet pre toga mora biti pronađen.
    /// Ako ima potvrđeno poklapanje, i povezani predmet se označava kao vraćen.
    /// </summary>
    public async Task<int> OznaciVracenoAsync(
        int predmetId,
        int trenutniKorisnikId,
        bool jeAdmin,
        CancellationToken cancellationToken = default)
    {
        Predmet postojeci = await _itemRepository.GetByIdAsync(predmetId, cancellationToken)
            ?? throw new InvalidOperationException("Predmet više ne postoji u bazi.");

        if (!jeAdmin && postojeci.KorisnikId != trenutniKorisnikId)
        {
            throw new UnauthorizedAccessException("Možete menjati samo svoje predmete.");
        }

        if (postojeci.Status == StatusPredmeta.Vracen)
        {
            throw new InvalidOperationException("Predmet je već označen kao vraćen.");
        }

        if (postojeci.Status != StatusPredmeta.Pronadjen)
        {
            throw new InvalidOperationException(
                "Predmet mora biti pronađen pre nego što ga označite kao vraćen. " +
                "Potvrdite odgovarajuće poklapanje.");
        }

        return await _matchingRepository.OznaciVracenoAsync(predmetId, cancellationToken);
    }

    /// <summary>
    /// Briše predmet uz proveru vlasništva (admin može sve).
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
