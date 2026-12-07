using System.Data.Common;
using FindIt.Models;
using MySql.Data.MySqlClient;

namespace FindIt.DataAccess;

/// <summary>
/// Pristup tabeli <c>poklapanja</c> i akcijama koje menjaju statuse
/// povezanih predmeta. Svi upiti su parametrizovani.
/// </summary>
public class MatchingRepository
{
    private const string SelectSql = """
        SELECT po.poklapanje_id,
               po.izgubljeni_id,
               po.pronadjeni_id,
               po.procenat_slicnosti,
               po.status,
               po.datum_kreiranja,
               pi.naziv AS izgubljeni_naziv,
               pi.korisnik_id AS izgubljeni_korisnik_id,
               pp.naziv AS pronadjeni_naziv,
               pp.korisnik_id AS pronadjeni_korisnik_id
        FROM poklapanja po
        JOIN predmeti pi ON pi.predmet_id = po.izgubljeni_id
        JOIN predmeti pp ON pp.predmet_id = po.pronadjeni_id
        """;

    /// <summary>
    /// Vraća poklapanje prema ID-u ili <c>null</c> ako ne postoji.
    /// </summary>
    public async Task<Poklapanje?> GetByIdAsync(
        int poklapanjeId,
        CancellationToken cancellationToken = default)
    {
        string sql = SelectSql + " WHERE po.poklapanje_id = @id LIMIT 1;";

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@id", poklapanjeId);

        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    /// <summary>
    /// Vraća sva poklapanja u kojima učestvuje dati predmet.
    /// </summary>
    public async Task<List<Poklapanje>> GetZaPredmetAsync(
        int predmetId,
        CancellationToken cancellationToken = default)
    {
        string sql = SelectSql +
            " WHERE po.izgubljeni_id = @id OR po.pronadjeni_id = @id" +
            " ORDER BY po.procenat_slicnosti DESC, po.poklapanje_id DESC;";

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@id", predmetId);

        List<Poklapanje> poklapanja = new();
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            poklapanja.Add(Map(reader));
        }

        return poklapanja;
    }

    /// <summary>
    /// Upisuje predlog poklapanja. Ako par već postoji, ažurira procenat
    /// samo dok je status „Predloženo“ (potvrđena/odbijena poklapanja se ne diraju).
    /// </summary>
    public async Task SacuvajPredlogAsync(
        int izgubljeniId,
        int pronadjeniId,
        decimal procenatSlicnosti,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO poklapanja
                (izgubljeni_id, pronadjeni_id, procenat_slicnosti, status)
            VALUES
                (@izgubljeni_id, @pronadjeni_id, @procenat, @predlozeno)
            ON DUPLICATE KEY UPDATE
                procenat_slicnosti = IF(status = @predlozeno, VALUES(procenat_slicnosti), procenat_slicnosti),
                datum_kreiranja = IF(status = @predlozeno, CURRENT_TIMESTAMP, datum_kreiranja);
            """;

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@izgubljeni_id", izgubljeniId);
        command.Parameters.AddWithValue("@pronadjeni_id", pronadjeniId);
        command.Parameters.AddWithValue("@procenat", procenatSlicnosti);
        command.Parameters.AddWithValue("@predlozeno", StatusPoklapanja.Predlozeno);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Potvrđuje poklapanje, oba predmeta označava kao pronađene i
    /// odbija ostale predloge koji uključuju iste predmete.
    /// </summary>
    public async Task PotvrdiAsync(Poklapanje poklapanje, CancellationToken cancellationToken = default)
    {
        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using MySqlTransaction transaction = connection.BeginTransaction();

        try
        {
            using (MySqlCommand command = new(
                "UPDATE poklapanja SET status = @status WHERE poklapanje_id = @id;",
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("@status", StatusPoklapanja.Potvrdjeno);
                command.Parameters.AddWithValue("@id", poklapanje.PoklapanjeId);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            using (MySqlCommand command = new(
                """
                UPDATE predmeti
                SET status = IF(status = @vracen, @vracen, @pronadjen)
                WHERE predmet_id IN (@izgubljeni_id, @pronadjeni_id);
                """,
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("@vracen", StatusPredmeta.Vracen);
                command.Parameters.AddWithValue("@pronadjen", StatusPredmeta.Pronadjen);
                command.Parameters.AddWithValue("@izgubljeni_id", poklapanje.IzgubljeniId);
                command.Parameters.AddWithValue("@pronadjeni_id", poklapanje.PronadjeniId);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            using (MySqlCommand command = new(
                """
                UPDATE poklapanja
                SET status = @odbijeno
                WHERE status = @predlozeno
                  AND poklapanje_id <> @id
                  AND (izgubljeni_id IN (@izgubljeni_id, @pronadjeni_id)
                       OR pronadjeni_id IN (@izgubljeni_id, @pronadjeni_id));
                """,
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("@odbijeno", StatusPoklapanja.Odbijeno);
                command.Parameters.AddWithValue("@predlozeno", StatusPoklapanja.Predlozeno);
                command.Parameters.AddWithValue("@id", poklapanje.PoklapanjeId);
                command.Parameters.AddWithValue("@izgubljeni_id", poklapanje.IzgubljeniId);
                command.Parameters.AddWithValue("@pronadjeni_id", poklapanje.PronadjeniId);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <summary>
    /// Odbija predlog poklapanja.
    /// </summary>
    public async Task<bool> OdbijAsync(int poklapanjeId, CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE poklapanja
            SET status = @odbijeno
            WHERE poklapanje_id = @id AND status = @predlozeno;
            """;

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@odbijeno", StatusPoklapanja.Odbijeno);
        command.Parameters.AddWithValue("@predlozeno", StatusPoklapanja.Predlozeno);
        command.Parameters.AddWithValue("@id", poklapanjeId);

        int rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    /// <summary>
    /// Označava predmet kao vraćen. Ako predmet ima potvrđeno poklapanje,
    /// i povezani predmet se označava kao vraćen (u istoj transakciji).
    /// </summary>
    /// <returns>Broj predmeta čiji je status promenjen.</returns>
    public async Task<int> OznaciVracenoAsync(
        int predmetId,
        CancellationToken cancellationToken = default)
    {
        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using MySqlTransaction transaction = connection.BeginTransaction();

        try
        {
            int ukupno;

            using (MySqlCommand command = new(
                "UPDATE predmeti SET status = @vracen WHERE predmet_id = @id;",
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("@vracen", StatusPredmeta.Vracen);
                command.Parameters.AddWithValue("@id", predmetId);
                ukupno = await command.ExecuteNonQueryAsync(cancellationToken);
            }

            using (MySqlCommand command = new(
                """
                UPDATE predmeti p
                JOIN poklapanja po
                  ON po.izgubljeni_id = p.predmet_id OR po.pronadjeni_id = p.predmet_id
                SET p.status = @vracen
                WHERE po.status = @potvrdjeno
                  AND (po.izgubljeni_id = @id OR po.pronadjeni_id = @id)
                  AND p.predmet_id <> @id;
                """,
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("@vracen", StatusPredmeta.Vracen);
                command.Parameters.AddWithValue("@potvrdjeno", StatusPoklapanja.Potvrdjeno);
                command.Parameters.AddWithValue("@id", predmetId);
                ukupno += await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return ukupno;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static Poklapanje Map(DbDataReader reader)
    {
        return new Poklapanje
        {
            PoklapanjeId = reader.GetInt32(reader.GetOrdinal("poklapanje_id")),
            IzgubljeniId = reader.GetInt32(reader.GetOrdinal("izgubljeni_id")),
            PronadjeniId = reader.GetInt32(reader.GetOrdinal("pronadjeni_id")),
            ProcenatSlicnosti = reader.GetDecimal(reader.GetOrdinal("procenat_slicnosti")),
            Status = reader.GetString(reader.GetOrdinal("status")),
            DatumKreiranja = reader.GetDateTime(reader.GetOrdinal("datum_kreiranja")),
            IzgubljeniNaziv = reader.GetString(reader.GetOrdinal("izgubljeni_naziv")),
            PronadjeniNaziv = reader.GetString(reader.GetOrdinal("pronadjeni_naziv")),
            IzgubljeniKorisnikId = reader.GetInt32(reader.GetOrdinal("izgubljeni_korisnik_id")),
            PronadjeniKorisnikId = reader.GetInt32(reader.GetOrdinal("pronadjeni_korisnik_id"))
        };
    }
}
