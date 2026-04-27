using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class Register
    {
        /// <summary>
        /// 
        /// </summary>
        [Required]
        public string Benutzername { get; set; } = string.Empty;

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
        public string Addresse { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        [Required]
        public string Telefonnummer { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        [Required]
        [DataType(DataType.Password)]
        public string Passwort { get; set; } = string.Empty;
    }
}