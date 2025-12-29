using System.ComponentModel.DataAnnotations;

namespace ResoluteAutoWorks.Models
    {
    public class ServiceOrderItem
        {
        [Key]
        public int ServiceOrderItemId { get; set; }

        [Required]
        public int ServiceOrderId { get; set; }
        public ServiceOrder ServiceOrder { get; set; } = default!;

        public ServiceItemType ItemType { get; set; } = ServiceItemType.Part;

        // One of these will be set depending on ItemType
        public int? PartId { get; set; }
        public Part? Part { get; set; }

        public int? PackageId { get; set; }
        public Package? Package { get; set; }

        [Range(1, 100000)]
        public int Quantity { get; set; } = 1;

        [Range(0, 10000000)]
        public decimal UnitPrice { get; set; } = 0m;

        [Range(0, 10000000)]
        public decimal LineTotal { get; set; } = 0m;

        [StringLength(500)]
        public string? Notes { get; set; }
        }

    public enum ServiceItemType
        {
        Part = 0,
        Package = 1
        }
    }
