using System.ComponentModel.DataAnnotations;

namespace BookStore.Models
{
    public class Login
    {
        /// <summary>
        /// 
        /// </summary>
        [Required(ErrorMessage = "E-Mail ist erforderlich.")]
        [EmailAddress(ErrorMessage = "Bitte eine gültige E-Mail-Adresse eingeben.")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        [Required(ErrorMessage = "Passwort ist erforderlich.")]
        [DataType(DataType.Password)]
        public string Passwort { get; set; } = string.Empty;
    }
}