using System.ComponentModel.DataAnnotations;

namespace ResoluteAutoWorks.Models
    {
    public class VehiclePhoto
        {
        [Key]
        public int VehiclePhotoId { get; set; }

        [Required]
        public int VehicleId { get; set; }

        [Required, StringLength(260)]
        public string FileName { get; set; } = string.Empty;

        [Required, StringLength(300)]
        public string RelativePath { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Caption { get; set; }

        public int SortOrder { get; set; } = 0;

        public DateTime UploadedUtc { get; set; } = DateTime.UtcNow;

        public Vehicle? Vehicle { get; set; }
        }
    }
