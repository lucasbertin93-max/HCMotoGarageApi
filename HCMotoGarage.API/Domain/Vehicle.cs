using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCMotoGarage.API.Domain
{
    [Table("vehicles")]
    public class Vehicle
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("client_id")]
        public int ClientId { get; set; }

        [ForeignKey("ClientId")]
        public Client? Client { get; set; }

        [Column("brand")]
        [Required]
        [StringLength(50)]
        public string Brand { get; set; } = string.Empty; // Honda, Yamaha

        [Column("model")]
        [Required]
        [StringLength(100)]
        public string Model { get; set; } = string.Empty; // CG 160 Titan

        [Column("year")]
        public int? Year { get; set; }

        [Column("model_year")]
        public int? ModelYear { get; set; }

        [Column("plate")]
        [StringLength(10)]
        public string? Plate { get; set; }

        [Column("color")]
        [StringLength(30)]
        public string? Color { get; set; }

        [Column("current_km")]
        public int? CurrentKm { get; set; }

        [Column("notes")]
        public string? Notes { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
