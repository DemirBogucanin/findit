using System.Data.Common;
using FindIt.Models;
using MySql.Data.MySqlClient;

namespace FindIt.DataAccess;

/// <summary>
/// Agregirani upiti za statistiku i izveštaje.
/// </summary>
public class StatisticsRepository
{
    public async Task<StatistikaSa> GetSaAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                (SELECT COUNT(*) FROM predmeti) AS ukupno_predmeta,
                (SELECT COUNT(*) FROM predmeti WHERE tip = @izgubljeno) AS izgubljeno,
                (SELECT COUNT(*) FROM predmeti WHERE tip = @nadjeno) AS nadjeno,
                (SELECT COUNT(*) FROM predmeti WHERE status = @aktivan) AS aktivno,
                (SELECT COUNT(*) FROM predmeti WHERE status = @pronadjen) AS pronadjeno,
                (SELECT COUNT(*) FROM predmeti WHERE status = @vracen) AS vraceno,
                (SELECT COUNT(*) FROM korisnici) AS korisnika,
                (SELECT COUNT(*) FROM poklapanja) AS poklapanja,
                (SELECT COUNT(*) FROM poklapanja WHERE status = @potvrdjeno) AS potvrdjeno;
            """;

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@izgubljeno", TipPredmeta.Izgubljeno);
        command.Parameters.AddWithValue("@nadjeno", TipPredmeta.Nadjeno);
        command.Parameters.AddWithValue("@aktivan", StatusPredmeta.Aktivan);
        command.Parameters.AddWithValue("@pronadjen", StatusPredmeta.Pronadjen);
        command.Parameters.AddWithValue("@vracen", StatusPredmeta.Vracen);
        command.Parameters.AddWithValue("@potvrdjeno", StatusPoklapanja.Potvrdjeno);

        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);

        return new StatistikaSa
        {
            UkupnoPredmeta = DajInt(reader, "ukupno_predmeta"),
            Izgubljeno = DajInt(reader, "izgubljeno"),
            Nadjeno = DajInt(reader, "nadjeno"),
            Aktivno = DajInt(reader, "aktivno"),
            Pronadjeno = DajInt(reader, "pronadjeno"),
            Vraceno = DajInt(reader, "vraceno"),
            UkupnoKorisnika = DajInt(reader, "korisnika"),
            UkupnoPoklapanja = DajInt(reader, "poklapanja"),
            PotvrdjenoPoklapanja = DajInt(reader, "potvrdjeno")
        };
    }

    public async Task<List<StatistikaPoKategoriji>> GetPoKategorijamaAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT k.naziv AS naziv,
                   COUNT(p.predmet_id) AS ukupno,
                   COALESCE(SUM(p.tip = @izgubljeno), 0) AS izgubljeno,
                   COALESCE(SUM(p.tip = @nadjeno), 0) AS nadjeno,
                   COALESCE(SUM(p.status = @vracen), 0) AS vraceno
            FROM kategorije k
            LEFT JOIN predmeti p ON p.kategorija_id = k.kategorija_id
            GROUP BY k.kategorija_id, k.naziv
            ORDER BY ukupno DESC, k.naziv;
            """;

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@izgubljeno", TipPredmeta.Izgubljeno);
        command.Parameters.AddWithValue("@nadjeno", TipPredmeta.Nadjeno);
        command.Parameters.AddWithValue("@vracen", StatusPredmeta.Vracen);

        List<StatistikaPoKategoriji> stavke = new();
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            stavke.Add(new StatistikaPoKategoriji
            {
                Naziv = reader.GetString(reader.GetOrdinal("naziv")),
                Ukupno = DajInt(reader, "ukupno"),
                Izgubljeno = DajInt(reader, "izgubljeno"),
                Nadjeno = DajInt(reader, "nadjeno"),
                Vraceno = DajInt(reader, "vraceno")
            });
        }

        return stavke;
    }

    public async Task<List<StatistikaPoLokaciji>> GetPoLokacijamaAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT l.naziv AS naziv,
                   COUNT(p.predmet_id) AS ukupno,
                   COALESCE(SUM(p.status = @vracen), 0) AS vraceno
            FROM lokacije l
            LEFT JOIN predmeti p ON p.lokacija_id = l.lokacija_id
            GROUP BY l.lokacija_id, l.naziv
            ORDER BY ukupno DESC, l.naziv;
            """;

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@vracen", StatusPredmeta.Vracen);

        List<StatistikaPoLokaciji> stavke = new();
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            stavke.Add(new StatistikaPoLokaciji
            {
                Naziv = reader.GetString(reader.GetOrdinal("naziv")),
                Ukupno = DajInt(reader, "ukupno"),
                Vraceno = DajInt(reader, "vraceno")
            });
        }

        return stavke;
    }

    public async Task<List<StatistikaPoMesecu>> GetPoMesecimaAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT DATE_FORMAT(p.datum_dogadjaja, '%Y-%m') AS mesec,
                   COUNT(*) AS ukupno,
                   COALESCE(SUM(p.status = @vracen), 0) AS vraceno
            FROM predmeti p
            WHERE p.datum_dogadjaja >= DATE_SUB(CURDATE(), INTERVAL 12 MONTH)
            GROUP BY mesec
            ORDER BY mesec DESC;
            """;

        await using MySqlConnection connection = DatabaseConnection.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using MySqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@vracen", StatusPredmeta.Vracen);

        List<StatistikaPoMesecu> stavke = new();
        await using DbDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            stavke.Add(new StatistikaPoMesecu
            {
                Mesec = reader.GetString(reader.GetOrdinal("mesec")),
                Ukupno = DajInt(reader, "ukupno"),
                Vraceno = DajInt(reader, "vraceno")
            });
        }

        return stavke;
    }

    private static int DajInt(DbDataReader reader, string kolona)
    {
        return Convert.ToInt32(reader.GetValue(reader.GetOrdinal(kolona)));
    }
}
