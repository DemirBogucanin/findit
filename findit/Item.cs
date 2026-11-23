using System;

namespace findit
{
    /// <summary>
    /// Model jedne stavke (izgubljena/nađena stvar) iz tabele items.
    /// </summary>
    public class Item
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; }

        public string Category { get; set; }

        public string Location { get; set; }

        /// <summary>
        /// Dozvoljene vrednosti: <see cref="ItemStatus.Lost"/>,
        /// <see cref="ItemStatus.Found"/> ili <see cref="ItemStatus.Returned"/>.
        /// </summary>
        public string Status { get; set; } = ItemStatus.Lost;

        public DateTime DateLogged { get; set; } = DateTime.Now;

        public string ContactInfo { get; set; }
    }

    /// <summary>
    /// Vrednosti kolone status u bazi.
    /// </summary>
    public static class ItemStatus
    {
        public const string Lost = "Izgubljeno";
        public const string Found = "Nađeno";
        public const string Returned = "Vraćeno";

        public static readonly string[] All = { Lost, Found, Returned };
    }
}
