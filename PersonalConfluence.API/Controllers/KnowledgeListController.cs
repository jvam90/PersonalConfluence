using Microsoft.AspNetCore.Mvc;
using PersonalConfluence.API.Dtos;
using PersonalConfluence.Application.Features.KnowledgeList.Commands.CreateKnowledgeList;
using PersonalConfluence.Application.Features.KnowledgeList.Queries.QueryKnowledgeList;
using PersonalConfluence.Application.Utils;

namespace PersonalConfluence.API.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class KnowledgeListController : ControllerBase
    {
        private readonly ILogger<KnowledgeListController> _logger;
        private readonly IMediator mediator;

        public KnowledgeListController(ILogger<KnowledgeListController> logger, IMediator mediator)
        {
            _logger = logger;
            this.mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateKnowledgeList(CreateKnowledgeListDto createKnowledgeListDto)
        {
            var command = new CreateKnowledgeListCommand { Name = createKnowledgeListDto.Name, Description = createKnowledgeListDto.Description };
            await mediator.Send(command);
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<KnowledgeListDto>> GetById(Guid id)
        {
            var comando = new KnowledgeListQuery { Id = id };
            var result = await mediator.Send(comando);
            return result;
        }
    }
}
