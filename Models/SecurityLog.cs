using System.ComponentModel.DataAnnotations;

namespace SecureBusinessManager.Models
{
    public class SecurityLog
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Utilizator")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Eveniment")]
        public string EventType { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Descriere")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Adresă IP")]
        public string IpAddress { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nivel risc")]
        public string RiskLevel { get; set; } = "Scăzut";

        [Display(Name = "Data evenimentului")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}