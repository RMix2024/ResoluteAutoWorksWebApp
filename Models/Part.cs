using System.ComponentModel.DataAnnotations;

namespace ResoluteAutoWorks.Models
    {
    public class Part
        {
        [Key]
        public int PartId { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required, StringLength(60)]
        public string Category { get; set; } = "General";

        // Basic fitment (v1)
        [Range(1900, 2100)]
        public int? FitYearStart { get; set; }

        [Range(1900, 2100)]
        public int? FitYearEnd { get; set; }

        [StringLength(60)]
        public string? FitMake { get; set; }

        [StringLength(60)]
        public string? FitModel { get; set; }

        // Selling / inventory
        [Range(0, 1000000)]
        public decimal Price { get; set; }

        public bool IsUsed { get; set; } = true;

        [Range(0, 100000)]
        public int Quantity { get; set; } = 1;

        [StringLength(50)]
        public string? Sku { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

        // Photos
        public List<PartPhoto> Photos { get; set; } = new();
        }
    }
