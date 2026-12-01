using Microsoft.AspNetCore.Mvc;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FollowsController : ControllerBase
    {
        private readonly IFollowService _followService;

        public FollowsController(IFollowService followService)
        {
            _followService = followService;
        }

        [HttpGet]
        public IActionResult GetFollows(
            [FromQuery] Guid? followerId,
            [FromQuery] Guid? followingId)
        {
            return Ok(_followService.GetAllFollows(followerId, followingId));
        }

        [HttpGet("{id}")]
        public IActionResult GetFollowById(Guid id)
        {
            var follow = _followService.GetFollowById(id);

            if (follow == null)
            {
                return NotFound();
            }

            return Ok(follow);
        }

        [HttpGet("followers/{userId}")]
        public IActionResult GetFollowers(Guid userId)
        {
            return Ok(_followService.GetFollowers(userId));
        }

        [HttpGet("following/{userId}")]
        public IActionResult GetFollowing(Guid userId)
        {
            return Ok(_followService.GetFollowing(userId));
        }

        [HttpPost]
        public IActionResult CreateFollow([FromBody] CreateFollowDto dto)
        {
            var follow = _followService.CreateFollow(dto);

            if (follow == null)
            {
                return BadRequest("Invalid or duplicate follow request.");
            }

            return CreatedAtAction(
                nameof(GetFollowById),
                new { id = follow.Id },
                follow);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteFollow(Guid id)
        {
            var deleted = _followService.DeleteFollow(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}