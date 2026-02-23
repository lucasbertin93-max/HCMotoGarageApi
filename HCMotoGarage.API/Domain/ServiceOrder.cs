using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCMotoGarage.API.Domain
{
    [Table("service_orders")]
    public class ServiceOrder
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("client_id")]
        public int? ClientId { get; set; }

        [ForeignKey("ClientId")]
        public Client? Client { get; set; }

        [Column("vehicle_id")]
        public int? VehicleId { get; set; }

        [ForeignKey("VehicleId")]
        public Vehicle? Vehicle { get; set; }

        [Column("status")]
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "budget"; // budget, approved, in_progress, finished, canceled

        [Column("opened_at")]
        public DateTime OpenedAt { get; set; } = DateTime.UtcNow;

        [Column("finished_at")]
        public DateTime? FinishedAt { get; set; }

        [Column("total_products")]
        public decimal TotalProducts { get; set; } = 0;

        [Column("total_services")]
        public decimal TotalServices { get; set; } = 0;

        [Column("discount")]
        public decimal Discount { get; set; } = 0;

        [Column("total_amount")]
        public decimal TotalAmount { get; set; } = 0;

        [Column("observations")]
        public string? Observations { get; set; }

        [Column("technical_report")]
        public string? TechnicalReport { get; set; }

        // Navigation Properties
        public ICollection<ServiceOrderItem> Items { get; set; } = new List<ServiceOrderItem>();
    }
}
