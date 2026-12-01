using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet]
        public IActionResult GetMessages(
            [FromQuery] Guid? senderId,
            [FromQuery] Guid? receiverId)
        {
            return Ok(_messageService.GetAllMessages(senderId, receiverId));
        }

        [HttpGet("{id}")]
        public IActionResult GetMessageById(Guid id)
        {
            var message = _messageService.GetMessageById(id);

            if (message == null)
            {
                return NotFound();
            }

            return Ok(message);
        }

        [HttpGet("conversation")]
        public IActionResult GetConversation(
            [FromQuery] Guid userId,
            [FromQuery] Guid otherUserId)
        {
            return Ok(_messageService.GetConversation(userId, otherUserId));
        }

        [HttpPost]
        public IActionResult SendMessage([FromBody] CreateMessageDto dto)
        {
            var message = _messageService.SendMessage(dto);

            if (message == null)
            {
                return BadRequest("Invalid message request.");
            }

            return CreatedAtAction(
                nameof(GetMessageById),
                new { id = message.Id },
                message);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateMessage(
            Guid id,
            [FromBody] UpdateMessageDto dto)
        {
            var message = _messageService.UpdateMessage(id, dto);

            if (message == null)
            {
                return NotFound();
            }

            return Ok(message);
        }

        [HttpPatch("{id}/read")]
        public IActionResult MarkMessageAsRead(Guid id)
        {
            var updated = _messageService.MarkMessageAsRead(id);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMessage(Guid id)
        {
            var deleted = _messageService.DeleteMessage(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}