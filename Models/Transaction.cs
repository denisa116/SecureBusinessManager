using System.ComponentModel.DataAnnotations;

namespace SecureBusinessManager.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Client")]
        public int ClientId { get; set; }

        public Client? Client { get; set; }

        [Required]
        [Display(Name = "Tip tranzacție")]
        public string Type { get; set; } = "Încasare";

        [Required]
        [Range(0, 999999999)]
        [Display(Name = "Valoare")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Data tranzacției")]
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; } = "Confirmată";

        [Display(Name = "Descriere")]
        public string Description { get; set; } = string.Empty;
    }
}