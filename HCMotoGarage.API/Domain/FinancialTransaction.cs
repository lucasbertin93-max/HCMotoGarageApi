using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCMotoGarage.API.Domain
{
    [Table("financial_transactions")]
    public class FinancialTransaction
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("type")]
        [Required]
        [StringLength(10)]
        public string Type { get; set; } = "income"; // "income" or "expense"

        [Column("category")]
        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;
        // income: "service_order", "standalone_sale", "other_income"
        // expense: "rent", "utilities", "suppliers", "salaries", "taxes", "other_expense"

        [Column("description")]
        [Required]
        [StringLength(255)]
        public string Description { get; set; } = string.Empty;

        [Column("amount")]
        [Required]
        public decimal Amount { get; set; }

        [Column("payment_method")]
        [StringLength(30)]
        public string? PaymentMethod { get; set; } // "cash", "pix", "credit_card", "debit_card", "boleto"

        [Column("reference_id")]
        public int? ReferenceId { get; set; } // Link to ServiceOrder ID (if auto-generated)

        [Column("reference_type")]
        [StringLength(30)]
        public string? ReferenceType { get; set; } // "service_order"

        [Column("date")]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
