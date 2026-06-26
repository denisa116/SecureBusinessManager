using System.ComponentModel.DataAnnotations;

namespace SecureBusinessManager.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Număr factură")]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Client")]
        public int ClientId { get; set; }

        public Client? Client { get; set; }

        [Required]
        [Display(Name = "Data emiterii")]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Data scadenței")]
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(30);

        [Required]
        [Range(0, 999999999)]
        [Display(Name = "Valoare")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Status")]
        public string Status { get; set; } = "În așteptare";

        [Display(Name = "Descriere")]
        public string Description { get; set; } = string.Empty;
    }
}