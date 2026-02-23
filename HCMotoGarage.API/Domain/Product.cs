using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCMotoGarage.API.Domain
{
    [Table("products")]
    public class Product
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Column("barcode")]
        [StringLength(50)]
        public string? Barcode { get; set; }

        [Column("brand")]
        [StringLength(100)]
        public string? Brand { get; set; }

        [Column("application")]
        [StringLength(200)]
        public string? Application { get; set; }

        [Column("reference")]
        [StringLength(100)]
        public string? Reference { get; set; }

        [Column("cost_price")]
        public decimal? CostPrice { get; set; }

        [Column("sell_price")]
        [Required]
        public decimal SellPrice { get; set; }

        [Column("min_stock_level")]
        public int MinStockLevel { get; set; } = 5;

        [Column("quantity_on_hand")]
        public int QuantityOnHand { get; set; } = 0; // Physical Stock

        [Column("quantity_reserved")]
        public int QuantityReserved { get; set; } = 0; // Reserved in Open OS

        [Column("target_stock_days")]
        public int TargetStockDays { get; set; } = 30; // Desired days of stock coverage

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public int QuantityAvailable => QuantityOnHand - QuantityReserved;
    }
}
