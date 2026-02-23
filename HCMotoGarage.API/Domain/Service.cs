using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCMotoGarage.API.Domain
{
    [Table("services")]
    public class Service
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Column("code")]
        [StringLength(50)]
        public string? Code { get; set; }

        [Column("base_price")]
        public decimal? BasePrice { get; set; }

        [Column("estimated_time_minutes")]
        public int? EstimatedTimeMinutes { get; set; }

        [Column("active")]
        public bool Active { get; set; } = true;
    }
}
