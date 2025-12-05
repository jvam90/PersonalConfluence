using System.ComponentModel.DataAnnotations;

namespace PersonalConfluence.API.Dtos
{
    public class UpdateAttachmentRequest
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(2048)]
        public string URL { get; set; } = string.Empty;
    }
}
