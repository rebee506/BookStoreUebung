namespace BookStore.Models
{
    public class Warenkorb
    {
        /// <summary>
        /// 
        /// </summary>
        public long ProduktId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ProduktName { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        public decimal Preis { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string? ImgUrl { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int Menge { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public decimal Gesamtpreis => Preis * Menge;
    }
}