using System.ComponentModel.DataAnnotations;

namespace ResoluteAutoWorks.Models
    {
    public class Customer
        {
        [Key]
        public int CustomerId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress, StringLength(200)]
        public string? Email { get; set; }

        [Phone, StringLength(25)]
        public string? Phone { get; set; }

        [StringLength(200)]
        public string? AddressLine1 { get; set; }

        [StringLength(200)]
        public string? AddressLine2 { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(50)]
        public string? State { get; set; }

        [StringLength(20)]
        public string? Zip { get; set; }

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
        }
    }
