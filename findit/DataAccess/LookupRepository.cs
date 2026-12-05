using System.Data.Common;
using FindIt.Models;
using MySql.Data.MySqlClient;

namespace FindIt.DataAccess;

/// <summary>
/// Pristup šifrarnicima <c>kategorije</c> i <c>lokacije</c>.
/// </summary>
public class LookupRepository
{
    public async Task<List<Kategorija>> GetKategorijeAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT kategorija_id, naziv, opis FROM kategorije ORDER BY naziv;";
        List<Kategorija> kategorije = new();

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            kategorije.Add(new Kategorija
            {
                KategorijaId = reader.GetInt32(reader.GetOrdinal("kategorija_id")),
                Naziv = reader.GetString(reader.GetOrdinal("naziv")),
                Opis = reader.IsDBNull(reader.GetOrdinal("opis"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("opis"))
            });
        }

        return kategorije;
    }

    public async Task<List<Lokacija>> GetLokacijeAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT lokacija_id, naziv, opis FROM lokacije ORDER BY naziv;";
        List<Lokacija> lokacije = new();

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            lokacije.Add(new Lokacija
            {
                LokacijaId = reader.GetInt32(reader.GetOrdinal("lokacija_id")),
                Naziv = reader.GetString(reader.GetOrdinal("naziv")),
                Opis = reader.IsDBNull(reader.GetOrdinal("opis"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("opis"))
            });
        }

        return lokacije;
    }
}
