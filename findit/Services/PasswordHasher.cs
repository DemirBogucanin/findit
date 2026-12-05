using System.Security.Cryptography;
using System.Text;

namespace FindIt.Services;

/// <summary>
/// Pomoćna klasa za SHA-256 hashiranje lozinki.
/// Isti algoritam koristi i baza u testnim podacima (MySQL <c>SHA2(..., 256)</c>).
/// </summary>
public static class PasswordHasher
{
    /// <summary>
    /// Vraća SHA-256 hash u obliku malih heksadecimalnih znakova (64 znaka).
    /// </summary>
    public static string Hash(string lozinka)
    {
        if (string.IsNullOrEmpty(lozinka))
        {
            throw new ArgumentException("Lozinka ne smije biti prazna.", nameof(lozinka));
        }

        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(lozinka));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    /// <summary>
    /// Provjerava da li unijeta lozinka odgovara sačuvanom SHA-256 hashu.
    /// </summary>
    public static bool Verify(string lozinka, string ocekivaniHash)
    {
        if (string.IsNullOrEmpty(lozinka) || string.IsNullOrWhiteSpace(ocekivaniHash))
        {
            return false;
        }

        byte[] stvarni = Encoding.ASCII.GetBytes(Hash(lozinka));
        byte[] ocekivani = Encoding.ASCII.GetBytes(ocekivaniHash.Trim().ToLowerInvariant());

        return stvarni.Length == ocekivani.Length &&
               CryptographicOperations.FixedTimeEquals(stvarni, ocekivani);
    }
}
