using System.ComponentModel.DataAnnotations;

namespace HCMotoGarage.API.DTOs
{
    public class CreateServiceRequest
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Code { get; set; }

        public decimal? BasePrice { get; set; }

        public int? EstimatedTimeMinutes { get; set; }

        public bool Active { get; set; } = true;
    }

    public class UpdateServiceRequest : CreateServiceRequest { }

    public class ServiceResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
        public decimal? BasePrice { get; set; }
        public int? EstimatedTimeMinutes { get; set; }
        public bool Active { get; set; }
    }
}
