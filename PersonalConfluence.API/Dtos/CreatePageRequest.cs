using System.ComponentModel.DataAnnotations;

namespace PersonalConfluence.API.Dtos
{
    public class CreatePageRequest
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public Guid KnowledgeListId { get; set; }
    }
}
