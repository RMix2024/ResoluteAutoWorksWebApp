using System.ComponentModel.DataAnnotations;

namespace ResoluteAutoWorks.Models
    {
    public class Package
        {
        [Key]
        public int PackageId { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(0, 1000000)]
        public decimal Price { get; set; }

        [StringLength(60)]
        public string Category { get; set; } = "Performance";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
        }
    }
