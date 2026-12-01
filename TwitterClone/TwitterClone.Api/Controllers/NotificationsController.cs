using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public IActionResult GetNotifications(
            [FromQuery] Guid? userId,
            [FromQuery] string? type,
            [FromQuery] bool? isRead)
        {
            return Ok(
                _notificationService.GetNotifications(userId, type, isRead));
        }

        [HttpGet("{id}")]
        public IActionResult GetNotificationById(Guid id)
        {
            var notification =
                _notificationService.GetNotificationById(id);

            if (notification == null)
            {
                return NotFound();
            }

            return Ok(notification);
        }

        [HttpPost]
        public IActionResult CreateNotification(
            [FromBody] CreateNotificationDto dto)
        {
            var notification =
                _notificationService.CreateNotification(dto);

            if (notification == null)
            {
                return BadRequest("Invalid notification request.");
            }

            return CreatedAtAction(
                nameof(GetNotificationById),
                new { id = notification.Id },
                notification);
        }

        [HttpPatch("{id}/read")]
        public IActionResult MarkNotificationAsRead(Guid id)
        {
            var updated =
                _notificationService.MarkNotificationAsRead(id);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPatch("read-all")]
        public IActionResult MarkAllNotificationsAsRead(
            [FromQuery] Guid userId)
        {
            var count =
                _notificationService.MarkAllNotificationsAsRead(userId);

            return Ok(new
            {
                UserId = userId,
                UpdatedCount = count,
                Message = "All notifications marked as read."
            });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteNotification(Guid id)
        {
            var deleted =
                _notificationService.DeleteNotification(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}