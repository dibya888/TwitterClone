using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LikesController : ControllerBase
    {
        private readonly ILikeService _likeService;

        public LikesController(ILikeService likeService)
        {
            _likeService = likeService;
        }

        [HttpGet]
        public IActionResult GetLikes(
            [FromQuery] Guid? userId,
            [FromQuery] Guid? tweetId)
        {
            return Ok(_likeService.GetAllLikes(userId, tweetId));
        }

        [HttpGet("{id}")]
        public IActionResult GetLikeById(Guid id)
        {
            var like = _likeService.GetLikeById(id);

            if (like == null)
            {
                return NotFound();
            }

            return Ok(like);
        }

        [HttpPost]
        public IActionResult CreateLike([FromBody] CreateLikeDto dto)
        {
            var like = _likeService.CreateLike(dto);

            return CreatedAtAction(
                nameof(GetLikeById),
                new { id = like.Id },
                like);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteLike(Guid id)
        {
            var deleted = _likeService.DeleteLike(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}