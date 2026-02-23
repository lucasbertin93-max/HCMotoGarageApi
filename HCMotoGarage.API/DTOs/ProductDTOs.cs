using System.ComponentModel.DataAnnotations;

namespace HCMotoGarage.API.DTOs
{
    public class CreateProductRequest
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Barcode { get; set; }

        [StringLength(100)]
        public string? Brand { get; set; }

        [StringLength(200)]
        public string? Application { get; set; }

        [StringLength(100)]
        public string? Reference { get; set; }

        public decimal? CostPrice { get; set; }

        [Required]
        public decimal SellPrice { get; set; }

        public int MinStockLevel { get; set; } = 5;

        public int TargetStockDays { get; set; } = 30;

        public int QuantityOnHand { get; set; } = 0;
    }

    public class UpdateProductRequest : CreateProductRequest { }

    public class ProductResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Barcode { get; set; }
        public string? Brand { get; set; }
        public string? Application { get; set; }
        public string? Reference { get; set; }
        public decimal? CostPrice { get; set; }
        public decimal SellPrice { get; set; }
        public int MinStockLevel { get; set; }
        public int TargetStockDays { get; set; }
        public int QuantityOnHand { get; set; }
        public int QuantityReserved { get; set; }
        public int QuantityAvailable { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
