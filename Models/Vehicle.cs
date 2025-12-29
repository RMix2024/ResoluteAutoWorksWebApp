using System.ComponentModel.DataAnnotations;

namespace ResoluteAutoWorks.Models
    {
    public class Vehicle
        {
        [Key]
        public int VehicleId { get; set; }

        // VINs are 17 chars for modern vehicles (older classics can vary; we’ll allow 5-17)
        [Required, StringLength(17, MinimumLength = 5)]
        public string Vin { get; set; } = string.Empty;

        [Range(1900, 2100)]
        public int? Year { get; set; }

        [StringLength(60)]
        public string? Make { get; set; }

        [StringLength(60)]
        public string? Model { get; set; }

        [StringLength(60)]
        public string? Trim { get; set; }

        [Range(0, 2000000)]
        public int? Mileage { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        // Optional: if you also list vehicles for sale
        public bool IsForSale { get; set; } = false;

        [Range(0, 10000000)]
        public decimal? AskingPrice { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

        public List<VehiclePhoto> Photos { get; set; } = new();

        }
    }
