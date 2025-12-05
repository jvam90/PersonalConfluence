using Microsoft.AspNetCore.Mvc;
using PersonalConfluence.Application.Features.Attachment.Commands.CreateAttachment;
using PersonalConfluence.Application.Features.Attachment.Commands.UpdateAttachment;
using PersonalConfluence.Application.Features.Attachment.Commands.DeleteAttachment;
using PersonalConfluence.Application.Features.Attachment.Queries.GetAttachmentById;
using PersonalConfluence.Application.Features.Attachment.Dtos;
using PersonalConfluence.Application.Utils;
using PersonalConfluence.API.Dtos;

namespace PersonalConfluence.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttachmentsController : ControllerBase
    {
        private readonly ILogger<AttachmentsController> _logger;
        private readonly IMediator _mediator;

        public AttachmentsController(ILogger<AttachmentsController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAttachment([FromBody] CreateAttachmentRequest request)
        {
            var command = new CreateAttachmentCommand
            {
                Name = request.Name,
                URL = request.URL,
                PageId = request.PageId
            };
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetAttachmentById), new { id }, id);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AttachmentDto>> GetAttachmentById(Guid id)
        {
            var query = new GetAttachmentByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAttachment(Guid id, [FromBody] UpdateAttachmentRequest request)
        {
            var command = new UpdateAttachmentCommand
            {
                Id = id,
                Name = request.Name,
                URL = request.URL
            };
            var result = await _mediator.Send(command);

            if (result)
            {
                return NoContent();
            }

            return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttachment(Guid id)
        {
            var command = new DeleteAttachmentCommand { Id = id };
            var result = await _mediator.Send(command);

            if (result)
            {
                return NoContent();
            }

            return NotFound();
        }
    }
}
