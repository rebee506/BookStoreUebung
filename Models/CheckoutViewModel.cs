using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class CheckoutViewModel
    {
        /// <summary>
        /// 
        /// </summary>
        [Required]
        public string Rechnungsadresse { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        [Required]
        public string Lieferadresse { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        [Required]
        public string Telefonnummer { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        [Required]
        public string Zahlungsart { get; set; } = string.Empty;
    }
}