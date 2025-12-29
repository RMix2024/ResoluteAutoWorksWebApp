using System.ComponentModel.DataAnnotations;

namespace ResoluteAutoWorks.Models
    {
    public class ServiceOrder
        {
        [Key]
        public int ServiceOrderId { get; set; }

        [Required]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = default!;

        [Required]
        public int VehicleId { get; set; }
        public Vehicle Vehicle { get; set; } = default!;

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

        public ServiceOrderStatus Status { get; set; } = ServiceOrderStatus.Quoted;

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Range(0, 10000000)]
        public decimal LaborTotal { get; set; } = 0m;

        [Range(0, 10000000)]
        public decimal PartsTotal { get; set; } = 0m;

        [Range(0, 10000000)]
        public decimal GrandTotal { get; set; } = 0m;
        }

    public enum ServiceOrderStatus
        {
        Quoted = 0,
        Approved = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4
        }
    }
