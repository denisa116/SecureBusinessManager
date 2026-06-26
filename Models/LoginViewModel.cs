using System.ComponentModel.DataAnnotations;

namespace SecureBusinessManager.Models
{
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Nume utilizator")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Parolă")]
        public string Password { get; set; } = string.Empty;
    }
}