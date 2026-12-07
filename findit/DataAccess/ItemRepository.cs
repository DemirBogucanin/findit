using System.Data.Common;
using System.Text;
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
    public Task<List<Predmet>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return SearchAsync(new PretragaFilter(), cancellationToken);
    }

    /// <summary>
    /// Napredna pretraga po tekstu, kategoriji, lokaciji, tipu, statusu,
    /// datumu i korisniku. Svi uslovi su opcioni.
    /// </summary>
    public async Task<List<Predmet>> SearchAsync(
        PretragaFilter filter,
        CancellationToken cancellationToken = default)
    {
        StringBuilder sql = new(SelectSql);
        sql.Append(" WHERE 1 = 1");

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(string.Empty, connection);

        if (!string.IsNullOrWhiteSpace(filter.Tekst))
        {
            sql.Append(" AND (p.naziv LIKE @tekst OR p.opis LIKE @tekst)");
            command.Parameters.AddWithValue("@tekst", "%" + filter.Tekst.Trim() + "%");
        }

        if (filter.KategorijaId is > 0)
        {
            sql.Append(" AND p.kategorija_id = @kategorija_id");
            command.Parameters.AddWithValue("@kategorija_id", filter.KategorijaId.Value);
        }

        if (filter.LokacijaId is > 0)
        {
            sql.Append(" AND p.lokacija_id = @lokacija_id");
            command.Parameters.AddWithValue("@lokacija_id", filter.LokacijaId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Tip))
        {
            sql.Append(" AND p.tip = @tip");
            command.Parameters.AddWithValue("@tip", filter.Tip);
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            sql.Append(" AND p.status = @status");
            command.Parameters.AddWithValue("@status", filter.Status);
        }

        if (filter.DatumOd.HasValue)
        {
            sql.Append(" AND p.datum_dogadjaja >= @datum_od");
            command.Parameters.AddWithValue("@datum_od", filter.DatumOd.Value.Date);
        }

        if (filter.DatumDo.HasValue)
        {
            sql.Append(" AND p.datum_dogadjaja <= @datum_do");
            command.Parameters.AddWithValue("@datum_do", filter.DatumDo.Value.Date);
        }

        if (filter.KorisnikId is > 0)
        {
            sql.Append(" AND p.korisnik_id = @korisnik_id");
            command.Parameters.AddWithValue("@korisnik_id", filter.KorisnikId.Value);
        }

        sql.Append(" ORDER BY p.datum_kreiranja DESC, p.predmet_id DESC;");
        command.CommandText = sql.ToString();

        List<Predmet> predmeti = new();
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
    /// Vraća predmete suprotnog tipa koji nisu vraćeni (kandidati za uparivanje).
    /// </summary>
    public async Task<List<Predmet>> GetByTipAsync(
        string tip,
        int izuzmiPredmetId,
        CancellationToken cancellationToken = default)
    {
        string sql = SelectSql +
            " WHERE p.tip = @tip AND p.predmet_id <> @id AND p.status <> @vracen" +
            " ORDER BY p.datum_dogadjaja DESC, p.predmet_id DESC;";

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@tip", tip);
        command.Parameters.AddWithValue("@id", izuzmiPredmetId);
        command.Parameters.AddWithValue("@vracen", StatusPredmeta.Vracen);

        List<Predmet> predmeti = new();
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            predmeti.Add(Map(reader));
        }

        return predmeti;
    }

    /// <summary>
    /// Upisuje novi predmet i vraća dodeljeni ID.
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
    /// Ažurira postojeći predmet. Vraća <c>true</c> ako je red izmenjen.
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
    /// Menja samo status predmeta. Vraća <c>true</c> ako je red izmenjen.
    /// </summary>
    public async Task<bool> UpdateStatusAsync(
        int predmetId,
        string status,
        CancellationToken cancellationToken = default)
    {
        const string sql = "UPDATE predmeti SET status = @status WHERE predmet_id = @id;";

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@status", status);
        command.Parameters.AddWithValue("@id", predmetId);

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
            DatumIzmene = reader.GetDateTime(reader.GetOrdinal("datum_izmjene")),
            KorisnikPunoIme = reader.GetString(reader.GetOrdinal("korisnik_puno_ime")),
            KategorijaNaziv = reader.GetString(reader.GetOrdinal("kategorija_naziv")),
            LokacijaNaziv = reader.GetString(reader.GetOrdinal("lokacija_naziv"))
        };
    }
}
