using System;

namespace findit
{
    public static class KorisnikSession
    {
        public static int Id { get; set; } = -1;
        public static string Ime { get; set; } = "";
        public static string Prezime { get; set; } = "";
        public static string Email { get; set; } = "";
        public static bool IsLoggedIn => Id != -1;

        public static void Logout()
        {
            Id = -1;
            Ime = "";
            Prezime = "";
            Email = "";
        }
    }

    public class Predmet
    {
        public int Id { get; set; }
        public int KorisnikId { get; set; }
        public string KorisnikIme { get; set; }
        public string Tip { get; set; } // 'izgubljeno' ili 'pronadjeno'
        public string Naziv { get; set; }
        public string Kategorija { get; set; }
        public string Lokacija { get; set; }
        public DateTime Datum { get; set; }
        public string Opis { get; set; }
        public string Status { get; set; } // 'aktivan', 'pronadjen', 'vracen'
        public DateTime DatumKreiranja { get; set; }
    }
}
