using System.ComponentModel.DataAnnotations;

namespace PersonalConfluence.API.Dtos
{
    public class CreateKnowledgeListDto
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Description { get; set; } = string.Empty;
    }
}
