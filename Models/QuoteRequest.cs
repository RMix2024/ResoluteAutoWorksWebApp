using System.ComponentModel.DataAnnotations;

namespace ResoluteAutoWorks.Models
    {
    public class QuoteRequest
        {
        [Key]
        public int QuoteRequestId { get; set; }

        // Link to a known customer if available
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        // Link to a known vehicle if available
        public int? VehicleId { get; set; }
        public Vehicle? Vehicle { get; set; }

        // For quick entry before the vehicle exists in DB
        [StringLength(17)]
        public string? Vin { get; set; }

        [StringLength(1000)]
        public string? RequestedWork { get; set; }

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

        public QuoteStatus Status { get; set; } = QuoteStatus.New;
        }

    public enum QuoteStatus
        {
        New = 0,
        Contacted = 1,
        Quoted = 2,
        Approved = 3,
        Declined = 4,
        Completed = 5
        }
    }
