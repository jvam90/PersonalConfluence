using Microsoft.AspNetCore.Mvc;
using PersonalConfluence.API.Dtos;
using PersonalConfluence.Application.Features.KnowledgeList.Commands.CreateKnowledgeList;
using PersonalConfluence.Application.Features.KnowledgeList.Commands.DeleteKnowledgeList;
using PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryKnowledgeList;
using PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryAllKnowledgeLists;
using PersonalConfluence.Application.Utils;

namespace PersonalConfluence.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KnowledgeListsController : ControllerBase
    {
        private readonly ILogger<KnowledgeListsController> _logger;
        private readonly IMediator _mediator;

        public KnowledgeListsController(ILogger<KnowledgeListsController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateKnowledgeList(CreateKnowledgeListDto createKnowledgeListDto)
        {
            var command = new CreateKnowledgeListCommand 
            { 
                Name = createKnowledgeListDto.Name, 
                Description = createKnowledgeListDto.Description 
            };
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetKnowledgeListById), new { id }, id);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<KnowledgeListDto>> GetKnowledgeListById(Guid id)
        {
            var query = new KnowledgeListQuery { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<KnowledgeListDto>>> GetAllKnowledgeLists()
        {
            var query = new QueryAllKnowledgeListsQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKnowledgeList(Guid id)
        {
            var command = new DeleteKnowledgeListCommand { Id = id };
            var result = await _mediator.Send(command);
            
            if (result)
            {
                return NoContent();
            }
            
            return NotFound();
        }
    }
}
