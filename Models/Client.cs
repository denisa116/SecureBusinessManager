using System.ComponentModel.DataAnnotations;

namespace SecureBusinessManager.Models
{
    public class Client
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nume client")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Telefon")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; } = "Activ";

        [Display(Name = "Valoare contracte")]
        [Range(0, 999999999)]
        public decimal ContractValue { get; set; }

        [Display(Name = "Data înregistrării")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<Invoice> Invoices { get; set; } = new List<Invoice>();

        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}