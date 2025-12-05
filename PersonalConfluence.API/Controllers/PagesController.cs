using Microsoft.AspNetCore.Mvc;
using PersonalConfluence.Application.Features.Page.Commands.CreatePage;
using PersonalConfluence.Application.Features.Page.Commands.UpdatePage;
using PersonalConfluence.Application.Features.Page.Commands.DeletePage;
using PersonalConfluence.Application.Features.Page.Queries.GetPageById;
using PersonalConfluence.Application.Features.KnowledgeList.Queries.Dtos;
using PersonalConfluence.Application.Utils;
using PersonalConfluence.API.Dtos;

namespace PersonalConfluence.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagesController : ControllerBase
    {
        private readonly ILogger<PagesController> _logger;
        private readonly IMediator _mediator;

        public PagesController(ILogger<PagesController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePage([FromBody] CreatePageRequest request)
        {
            var command = new CreatePageCommand
            {
                Title = request.Title,
                Content = request.Content,
                KnowledgeListId = request.KnowledgeListId
            };
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetPageById), new { id }, id);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PageDto>> GetPageById(Guid id)
        {
            var query = new GetPageByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePage(Guid id, [FromBody] UpdatePageRequest request)
        {
            var command = new UpdatePageCommand
            {
                Id = id,
                Title = request.Title,
                Content = request.Content
            };
            var result = await _mediator.Send(command);

            if (result)
            {
                return NoContent();
            }

            return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePage(Guid id)
        {
            var command = new DeletePageCommand { Id = id };
            var result = await _mediator.Send(command);

            if (result)
            {
                return NoContent();
            }

            return NotFound();
        }
    }
}
