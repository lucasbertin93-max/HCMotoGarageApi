using System.ComponentModel.DataAnnotations;

namespace HCMotoGarage.API.DTOs
{
    public class CreateClientRequest
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Document { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        public string? Address { get; set; }
    }

    public class UpdateClientRequest : CreateClientRequest { }

    public class ClientResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Document { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
