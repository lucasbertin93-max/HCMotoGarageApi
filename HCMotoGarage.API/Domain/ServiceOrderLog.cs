using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCMotoGarage.API.Domain
{
    [Table("service_order_logs")]
    public class ServiceOrderLog
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("service_order_id")]
        public int ServiceOrderId { get; set; }

        [ForeignKey("ServiceOrderId")]
        public ServiceOrder? ServiceOrder { get; set; }

        [Column("action")]
        [Required]
        [StringLength(50)]
        public string Action { get; set; } = string.Empty; // "Finish", "Reopen"

        [Column("user")]
        [Required]
        [StringLength(100)]
        public string User { get; set; } = string.Empty;

        [Column("details")]
        public string? Details { get; set; }

        [Column("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
