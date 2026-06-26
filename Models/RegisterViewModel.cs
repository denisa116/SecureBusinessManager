using System.ComponentModel.DataAnnotations;

namespace SecureBusinessManager.Models
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Nume complet")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nume utilizator")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Parolă")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Parolele nu coincid.")]
        [Display(Name = "Confirmare parolă")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}