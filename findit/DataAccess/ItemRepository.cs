using System.Data.Common;
using FindIt.Models;
using MySql.Data.MySqlClient;

namespace FindIt.DataAccess;

/// <summary>
/// Pristup tabeli <c>predmeti</c>. Svi upiti su parametrizovani.
/// </summary>
public class ItemRepository
{
    private const string SelectSql = """
        SELECT p.predmet_id,
               p.korisnik_id,
               p.kategorija_id,
               p.lokacija_id,
               p.tip,
               p.naziv,
               p.opis,
               p.datum_dogadjaja,
               p.status,
               p.kontakt,
               p.datum_kreiranja,
               p.datum_izmjene,
               CONCAT(k.ime, ' ', k.prezime) AS korisnik_puno_ime,
               kat.naziv AS kategorija_naziv,
               l.naziv AS lokacija_naziv
        FROM predmeti p
        JOIN korisnici k ON k.korisnik_id = p.korisnik_id
        JOIN kategorije kat ON kat.kategorija_id = p.kategorija_id
        JOIN lokacije l ON l.lokacija_id = p.lokacija_id
        """;

    /// <summary>
    /// Vraća sve predmete sa nazivima kategorije, lokacije i korisnika.
    /// </summary>
    public async Task<List<Predmet>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        string sql = SelectSql + " ORDER BY p.datum_kreiranja DESC, p.predmet_id DESC;";
        List<Predmet> predmeti = new();

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            predmeti.Add(Map(reader));
        }

        return predmeti;
    }

    /// <summary>
    /// Vraća jedan predmet prema ID-u ili <c>null</c> ako ne postoji.
    /// </summary>
    public async Task<Predmet?> GetByIdAsync(int predmetId, CancellationToken cancellationToken = default)
    {
        string sql = SelectSql + " WHERE p.predmet_id = @id LIMIT 1;";

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@id", predmetId);

        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    /// <summary>
    /// Upisuje novi predmet i vraća dodijeljeni ID.
    /// </summary>
    public async Task<int> InsertAsync(Predmet predmet, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO predmeti
                (korisnik_id, kategorija_id, lokacija_id, tip, naziv,
                 opis, datum_dogadjaja, status, kontakt)
            VALUES
                (@korisnik_id, @kategorija_id, @lokacija_id, @tip, @naziv,
                 @opis, @datum_dogadjaja, @status, @kontakt);
            """;

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        DodajParametre(command, predmet);

        await command.ExecuteNonQueryAsync(cancellationToken);
        return checked((int)command.LastInsertedId);
    }

    /// <summary>
    /// Ažurira postojeći predmet. Vraća <c>true</c> ako je red izmijenjen.
    /// </summary>
    public async Task<bool> UpdateAsync(Predmet predmet, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE predmeti
            SET korisnik_id = @korisnik_id,
                kategorija_id = @kategorija_id,
                lokacija_id = @lokacija_id,
                tip = @tip,
                naziv = @naziv,
                opis = @opis,
                datum_dogadjaja = @datum_dogadjaja,
                status = @status,
                kontakt = @kontakt
            WHERE predmet_id = @predmet_id;
            """;

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        DodajParametre(command, predmet);
        command.Parameters.AddWithValue("@predmet_id", predmet.PredmetId);

        int rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    /// <summary>
    /// Briše predmet. Povezana poklapanja se brišu kaskadno (FK u bazi).
    /// </summary>
    public async Task<bool> DeleteAsync(int predmetId, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM predmeti WHERE predmet_id = @id;";

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@id", predmetId);

        int rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    private static void DodajParametre(MySqlCommand command, Predmet predmet)
    {
        command.Parameters.AddWithValue("@korisnik_id", predmet.KorisnikId);
        command.Parameters.AddWithValue("@kategorija_id", predmet.KategorijaId);
        command.Parameters.AddWithValue("@lokacija_id", predmet.LokacijaId);
        command.Parameters.AddWithValue("@tip", predmet.Tip);
        command.Parameters.AddWithValue("@naziv", predmet.Naziv);
        command.Parameters.AddWithValue("@opis", (object?)predmet.Opis ?? DBNull.Value);
        command.Parameters.AddWithValue("@datum_dogadjaja", predmet.DatumDogadjaja.Date);
        command.Parameters.AddWithValue("@status", predmet.Status);
        command.Parameters.AddWithValue("@kontakt", (object?)predmet.Kontakt ?? DBNull.Value);
    }

    private static Predmet Map(DbDataReader reader)
    {
        return new Predmet
        {
            PredmetId = reader.GetInt32(reader.GetOrdinal("predmet_id")),
            KorisnikId = reader.GetInt32(reader.GetOrdinal("korisnik_id")),
            KategorijaId = reader.GetInt32(reader.GetOrdinal("kategorija_id")),
            LokacijaId = reader.GetInt32(reader.GetOrdinal("lokacija_id")),
            Tip = reader.GetString(reader.GetOrdinal("tip")),
            Naziv = reader.GetString(reader.GetOrdinal("naziv")),
            Opis = reader.IsDBNull(reader.GetOrdinal("opis"))
                ? null
                : reader.GetString(reader.GetOrdinal("opis")),
            DatumDogadjaja = reader.GetDateTime(reader.GetOrdinal("datum_dogadjaja")),
            Status = reader.GetString(reader.GetOrdinal("status")),
            Kontakt = reader.IsDBNull(reader.GetOrdinal("kontakt"))
                ? null
                : reader.GetString(reader.GetOrdinal("kontakt")),
            DatumKreiranja = reader.GetDateTime(reader.GetOrdinal("datum_kreiranja")),
            DatumIzmjene = reader.GetDateTime(reader.GetOrdinal("datum_izmjene")),
            KorisnikPunoIme = reader.GetString(reader.GetOrdinal("korisnik_puno_ime")),
            KategorijaNaziv = reader.GetString(reader.GetOrdinal("kategorija_naziv")),
            LokacijaNaziv = reader.GetString(reader.GetOrdinal("lokacija_naziv"))
        };
    }
}
