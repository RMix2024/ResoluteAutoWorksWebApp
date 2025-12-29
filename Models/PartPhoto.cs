using System.ComponentModel.DataAnnotations;

namespace ResoluteAutoWorks.Models
    {
    public class PartPhoto
        {
        [Key]
        public int PartPhotoId { get; set; }

        [Required]
        public int PartId { get; set; }

        [Required, StringLength(255)]
        public string RelativePath { get; set; } = string.Empty;

        [StringLength(255)]
        public string? FileName { get; set; }

        [StringLength(200)]
        public string? Caption { get; set; }

        public int SortOrder { get; set; } = 0;

        public DateTime UploadedUtc { get; set; } = DateTime.UtcNow;

        // Navigation
        public Part? Part { get; set; }
        }
    }
