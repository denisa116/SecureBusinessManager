using System.ComponentModel.DataAnnotations;

namespace SecureBusinessManager.Models
{
    public class AppUser
    {
        public int Id { get; set; }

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
        [Display(Name = "Parolă hash-uită")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Rol")]
        public string Role { get; set; } = "User";

        [Display(Name = "Cont activ")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Încercări eșuate")]
        public int FailedLoginAttempts { get; set; } = 0;

        [Display(Name = "Ultima încercare eșuată")]
        public DateTime? LastFailedLoginAt { get; set; }

        [Display(Name = "Creat la")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}