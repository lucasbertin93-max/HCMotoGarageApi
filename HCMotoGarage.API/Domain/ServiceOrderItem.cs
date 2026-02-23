using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCMotoGarage.API.Domain
{
    [Table("service_order_items")]
    public class ServiceOrderItem
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("service_order_id")]
        public int ServiceOrderId { get; set; }

        [ForeignKey("ServiceOrderId")]
        public ServiceOrder? ServiceOrder { get; set; }

        [Column("item_type")]
        [Required]
        [StringLength(10)]
        public string ItemType { get; set; } = string.Empty; // 'product' or 'service'

        [Column("item_id")]
        public int ItemId { get; set; }

        [Column("description")]
        [StringLength(200)]
        public string? Description { get; set; }

        [Column("unit_price")]
        public decimal UnitPrice { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; } = 1;

        [Column("subtotal")]
        public decimal Subtotal { get; set; }
    }
}
