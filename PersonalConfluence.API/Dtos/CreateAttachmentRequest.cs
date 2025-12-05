using System.ComponentModel.DataAnnotations;

namespace PersonalConfluence.API.Dtos
{
    public class CreateAttachmentRequest
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(2048)]
        public string URL { get; set; } = string.Empty;

        [Required]
        public Guid PageId { get; set; }
    }
}
