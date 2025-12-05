using System.ComponentModel.DataAnnotations;

namespace PersonalConfluence.API.Dtos
{
    public class UpdatePageRequest
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
