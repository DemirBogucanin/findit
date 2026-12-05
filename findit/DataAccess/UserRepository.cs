using System.Data.Common;
using FindIt.Models;
using MySql.Data.MySqlClient;

namespace FindIt.DataAccess;

/// <summary>
/// Pristup tabeli <c>korisnici</c>. Svi upiti su parametrizovani.
/// </summary>
public class UserRepository
{
    private const string Columns =
        "korisnik_id, ime, prezime, email, lozinka_hash, telefon, uloga, datum_registracije";

    /// <summary>
    /// Vraća korisnika prema emailu ili <c>null</c> ako ne postoji.
    /// </summary>
    public async Task<Korisnik?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        string sql = $"SELECT {Columns} FROM korisnici WHERE email = @email LIMIT 1;";

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@email", email.Trim().ToLowerInvariant());

        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    /// <summary>
    /// Vraća korisnika prema ID-u ili <c>null</c> ako ne postoji.
    /// </summary>
    public async Task<Korisnik?> GetByIdAsync(int korisnikId, CancellationToken cancellationToken = default)
    {
        string sql = $"SELECT {Columns} FROM korisnici WHERE korisnik_id = @id LIMIT 1;";

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@id", korisnikId);

        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    /// <summary>
    /// Provjerava da li email već postoji u bazi.
    /// </summary>
    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM korisnici WHERE email = @email);";

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@email", email.Trim().ToLowerInvariant());

        object? result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt64(result) > 0;
    }

    /// <summary>
    /// Upisuje novog korisnika i vraća dodijeljeni ID.
    /// </summary>
    public async Task<int> InsertAsync(Korisnik korisnik, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO korisnici (ime, prezime, email, lozinka_hash, telefon, uloga)
            VALUES (@ime, @prezime, @email, @lozinka_hash, @telefon, @uloga);
            """;

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@ime", korisnik.Ime);
        command.Parameters.AddWithValue("@prezime", korisnik.Prezime);
        command.Parameters.AddWithValue("@email", korisnik.Email);
        command.Parameters.AddWithValue("@lozinka_hash", korisnik.LozinkaHash);
        command.Parameters.AddWithValue("@telefon", (object?)korisnik.Telefon ?? DBNull.Value);
        command.Parameters.AddWithValue("@uloga", korisnik.Uloga);

        await command.ExecuteNonQueryAsync(cancellationToken);
        return checked((int)command.LastInsertedId);
    }

    private static Korisnik Map(DbDataReader reader)
    {
        return new Korisnik
        {
            KorisnikId = reader.GetInt32(reader.GetOrdinal("korisnik_id")),
            Ime = reader.GetString(reader.GetOrdinal("ime")),
            Prezime = reader.GetString(reader.GetOrdinal("prezime")),
            Email = reader.GetString(reader.GetOrdinal("email")),
            LozinkaHash = reader.GetString(reader.GetOrdinal("lozinka_hash")),
            Telefon = reader.IsDBNull(reader.GetOrdinal("telefon"))
                ? null
                : reader.GetString(reader.GetOrdinal("telefon")),
            Uloga = reader.GetString(reader.GetOrdinal("uloga")),
            DatumRegistracije = reader.GetDateTime(reader.GetOrdinal("datum_registracije"))
        };
    }
}
