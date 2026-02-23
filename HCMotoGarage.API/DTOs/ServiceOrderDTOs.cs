using System.ComponentModel.DataAnnotations;

namespace HCMotoGarage.API.DTOs
{
    public class CreateServiceOrderRequest
    {
        public int? ClientId { get; set; }

        public int? VehicleId { get; set; }

        public string? Observations { get; set; }
    }

    public class AddServiceOrderItemRequest
    {
        [Required]
        [StringLength(10)]
        public string ItemType { get; set; } = "product"; // 'product' or 'service'

        [Required]
        public int ItemId { get; set; }

        public int Quantity { get; set; } = 1;
        
        // Optional override for price, otherwise uses current catalog price
        public decimal? UnitPrice { get; set; }
    }

    public class UpdateServiceOrderStatusRequest
    {
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = string.Empty; // approved, in_progress, finished, canceled
    }

    public class UpdateServiceOrderDetailsRequest
    {
        public int? ClientId { get; set; }
        public int? VehicleId { get; set; }
        public string? Observations { get; set; }
        public string? TechnicalReport { get; set; }
    }

    public class ServiceOrderItemResponse
    {
        public int Id { get; set; }
        public string ItemType { get; set; } = string.Empty;
        public int ItemId { get; set; }
        public string? Description { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class ServiceOrderResponse
    {
        public int Id { get; set; }
        public int? ClientId { get; set; } // Nullable because Client could be deleted? (Unlikely but safe)
        public string? ClientName { get; set; }
        public int? VehicleId { get; set; }
        public string? VehicleModel { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime OpenedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public decimal TotalProducts { get; set; }
        public decimal TotalServices { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Observations { get; set; }
        public string? TechnicalReport { get; set; }
        public List<ServiceOrderItemResponse> Items { get; set; } = new List<ServiceOrderItemResponse>();
    }
}
