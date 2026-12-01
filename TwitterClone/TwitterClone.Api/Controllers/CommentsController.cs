using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost]
        public IActionResult CreateComment(
            [FromBody] CreateCommentDto dto)
        {
            var comment = _commentService.CreateComment(dto);

            if (comment == null)
            {
                return BadRequest("Invalid comment request.");
            }

            return CreatedAtAction(
                nameof(GetCommentById),
                new { commentId = comment.Id },
                comment);
        }

        [HttpGet("{commentId}")]
        public IActionResult GetCommentById(Guid commentId)
        {
            var comment =
                _commentService.GetCommentById(commentId);

            if (comment == null)
            {
                return NotFound();
            }

            return Ok(comment);
        }

        [HttpDelete("{commentId}")]
        public IActionResult DeleteComment(Guid commentId)
        {
            var deleted =
                _commentService.DeleteComment(commentId);

            if (!deleted)
            {
                return NotFound();
            }

            return Ok(new
            {
                CommentId = commentId,
                Message = "Comment deleted successfully!"
            });
        }

        [HttpGet]
        public IActionResult GetComments()
        {
            return Ok(_commentService.GetAllComments());
        }
    }
}