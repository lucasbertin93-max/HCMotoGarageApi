using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCMotoGarage.API.Domain
{
    [Table("users")]
    public class User
    {
        [Key]
        [Column("id")]
        [StringLength(128)]
        public string Id { get; set; } = string.Empty; // Firebase UID

        [Column("email")]
        [Required]
        [StringLength(255)]
        public string Email { get; set; } = string.Empty;

        [Column("full_name")]
        [StringLength(100)]
        public string? FullName { get; set; }

        [Column("role")]
        [StringLength(20)]
        public string Role { get; set; } = "owner"; // owner, mechanic

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
