using System.ComponentModel.DataAnnotations;

namespace HCMotoGarage.API.DTOs
{
    public class CreateVehicleRequest
    {
        [Required]
        public int ClientId { get; set; }

        [Required]
        [StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Model { get; set; } = string.Empty;

        public int? Year { get; set; }

        public int? ModelYear { get; set; }

        [StringLength(10)]
        public string? Plate { get; set; }

        [StringLength(30)]
        public string? Color { get; set; }

        public int? CurrentKm { get; set; }

        public string? Notes { get; set; }
    }

    public class UpdateVehicleRequest : CreateVehicleRequest { }

    public class VehicleResponse
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string? ClientName { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int? Year { get; set; }
        public string? Plate { get; set; }
        public string? Color { get; set; }
        public int? CurrentKm { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
