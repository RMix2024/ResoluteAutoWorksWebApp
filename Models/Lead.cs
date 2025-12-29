using System.ComponentModel.DataAnnotations;

namespace ResoluteAutoWorks.Models
    {
    public class Lead
        {
        [Key]
        public int LeadId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [EmailAddress, StringLength(200)]
        public string? Email { get; set; }

        [Phone, StringLength(25)]
        public string? Phone { get; set; }

        [StringLength(500)]
        public string? Message { get; set; }

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

        public bool IsContacted { get; set; } = false;
        }
    }
